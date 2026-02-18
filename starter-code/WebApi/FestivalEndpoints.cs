using AppServices;
using Microsoft.EntityFrameworkCore;

namespace WebApi;

public static class FestivalEndpoints
{
    public static IEndpointRouteBuilder MapFestivalEndpoints(this IEndpointRouteBuilder app)
    {
        // ── GET endpoints (provided) ────────────────────────────────────

        app.MapGet("/artists", async (ApplicationDataContext db) =>
                await db.Artists.ToListAsync())
            .WithDescription("Gets all artists.");

        app.MapGet("/stages", async (ApplicationDataContext db) =>
                await db.Stages.ToListAsync())
            .WithDescription("Gets all stages.");

        app.MapGet("/events", async (ApplicationDataContext db) =>
                await db.Events.Include(e => e.Artist).Include(e => e.Stage).ToListAsync())
            .WithDescription("Gets all events including artist and stage details.");

        // ── File upload endpoint (provided) ─────────────────────────────

        app.MapPost("/upload", UploadFestivalFile)
            .Accepts<IFormFile>("multipart/form-data")
            .DisableAntiforgery()
            .Produces<FestivalUploadResultDto>(StatusCodes.Status201Created)
            .Produces<FestivalUploadErrorDto>(StatusCodes.Status400BadRequest)
            .WithDescription("Uploads a festival .json file, parses it, validates it, stores it, and returns the created data.");

        // Why `.Accepts<IFormFile>("multipart/form-data")`?
        // - Uploading files via HTTP is typically done using the `multipart/form-data` content type.
        // - The client sends a "form" with fields; one of those fields is our `file`.
        // - In Swagger/OpenAPI, this tells tooling (e.g., Swagger UI) to render a file picker.
        //
        // Why `.DisableAntiforgery()`?
        // - ASP.NET Core can protect browser-based form posts with Anti-Forgery tokens (CSRF protection).
        // - For an API endpoint that is called from non-browser clients (or Swagger UI), this token is often
        //   not present. Disabling it avoids 400 errors during development.

        // TODO: Implement POST /artists - Create a new artist
        // Should validate that artist name is not empty, generate a GUID, and return 201 Created

        // TODO: Implement PATCH /events/{id} - Update an event's timing, type, or stage
        // Must validate ALL business logic rules (IFestivalLogic) before saving:
        //   - Festival Hours
        //   - Artist Collision
        //   - Stage Changeover (15 min)
        //   - Artist Recovery (60 min)
        //   - Soundcheck Protocol

        return app;
    }

    /// <summary>
    /// Receives a festival JSON file upload and creates corresponding records in the database.
    /// </summary>
    /// <remarks>
    /// High-level flow:
    /// 1) Validate that a file was uploaded.
    /// 2) Read uploaded file into a string.
    /// 3) Parse the domain model (<see cref="FestivalImportData"/>) using <see cref="IFestivalFileParser"/>.
    /// 4) Resolve or create Artist and Stage entities.
    /// 5) Create Event entities and validate via <see cref="IFestivalLogic"/>.
    /// 6) Persist everything and return the created data.
    ///
    /// Notes on parameters (Minimal APIs):
    /// - <paramref name="file"/> comes from the multipart form field named "file".
    /// - <paramref name="db"/>, <paramref name="parser"/>, <paramref name="logic"/> are resolved from
    ///   Dependency Injection (DI). They are NOT sent by the client.
    /// </remarks>
    private static async Task<IResult> UploadFestivalFile(
        IFormFile file,
        ApplicationDataContext db,
        IFestivalFileParser parser,
        IFestivalLogic logic)
    {
        // `IFormFile` is an abstraction over an uploaded file.
        // - `Length` is the file size in bytes.
        // - The content is streamed; it is NOT automatically loaded into memory.
        if (file is null || file.Length == 0)
        {
            return Results.BadRequest(new FestivalUploadErrorDto("EmptyFile", "No file uploaded or file is empty."));
        }

        string content;

        // Read the uploaded file stream into a string.
        // - `OpenReadStream()` gives us a readable stream for the uploaded content.
        // - `StreamReader` decodes bytes into text (UTF-8 by default).
        using (var stream = file.OpenReadStream())
        using (var reader = new StreamReader(stream))
        {
            content = await reader.ReadToEndAsync();
        }

        FestivalImportData parsed;
        try
        {
            parsed = parser.ParseFestivalData(content);
        }
        catch (FestivalParseException ex)
        {
            return Results.BadRequest(new FestivalUploadErrorDto(ex.ErrorCode.ToString(), ex.Message));
        }

        // ── Resolve or create Artists ───────────────────────────────────
        // For each parsed artist, check if one with the same name already exists.
        // If not, create a new one. This handles duplicates gracefully.
        var artistMap = new Dictionary<string, Artist>(StringComparer.OrdinalIgnoreCase);
        foreach (var pa in parsed.Artists)
        {
            var existing = await db.Artists.FirstOrDefaultAsync(a => a.Name == pa.Name);
            if (existing is not null)
            {
                artistMap[pa.Name] = existing;
            }
            else
            {
                var artist = new Artist
                {
                    Id = Guid.NewGuid(),
                    Name = pa.Name,
                    Adult = pa.Adult,
                    Description = pa.Description
                };
                db.Artists.Add(artist);
                artistMap[pa.Name] = artist;
            }
        }

        // ── Resolve or create Stages ────────────────────────────────────
        var stageMap = new Dictionary<string, Stage>(StringComparer.OrdinalIgnoreCase);
        var stageNames = parsed.Events.Select(e => e.StageName).Distinct(StringComparer.OrdinalIgnoreCase);
        foreach (var stageName in stageNames)
        {
            var existing = await db.Stages.FirstOrDefaultAsync(s => s.Name == stageName);
            if (existing is not null)
            {
                stageMap[stageName] = existing;
            }
            else
            {
                var stage = new Stage
                {
                    Id = Guid.NewGuid(),
                    Name = stageName
                };
                db.Stages.Add(stage);
                stageMap[stageName] = stage;
            }
        }

        // ── Create Events ─────────────────────────────────────────────
        var createdEvents = new List<Event>();
        foreach (var pe in parsed.Events)
        {
            if (!artistMap.TryGetValue(pe.ArtistName, out var artist))
            {
                return Results.BadRequest(new FestivalUploadErrorDto(
                    "UnknownArtist", $"Event references unknown artist '{pe.ArtistName}'."));
            }

            if (!stageMap.TryGetValue(pe.StageName, out var stage))
            {
                return Results.BadRequest(new FestivalUploadErrorDto(
                    "UnknownStage", $"Event references unknown stage '{pe.StageName}'."));
            }

            var eventType = pe.Type switch
            {
                "soundcheck" => EventType.Soundcheck,
                "performance" => EventType.Performance,
                "featuring-performance" => EventType.FeaturingPerformance,
                _ => throw new InvalidOperationException($"Unknown event type: {pe.Type}")
            };

            var evt = new Event
            {
                Id = Guid.NewGuid(),
                Type = eventType,
                ArtistId = artist.Id,
                Artist = artist,
                Begin = pe.Begin,
                End = pe.End,
                StageId = stage.Id,
                Stage = stage
            };

            createdEvents.Add(evt);
            db.Events.Add(evt);
        }

        // Add the entity graph to the DbContext and persist it.
        // - `SaveChangesAsync` executes INSERT statements.
        // - After saving, EF Core populates generated keys.
        await db.SaveChangesAsync();

        return Results.Created("/artists", new FestivalUploadResultDto(
            artistMap.Values.Select(a => new ArtistDto(a.Id, a.Name, a.Adult, a.Description)).ToList(),
            stageMap.Values.Select(s => new StageDto(s.Id, s.Name)).ToList(),
            createdEvents.Select(e => new EventDto(e.Id, e.Type.ToString(), e.ArtistId, e.Begin, e.End, e.StageId)).ToList()
        ));
    }
}

// ── DTOs ────────────────────────────────────────────────────────────────

public record ArtistDto(Guid Id, string Name, bool Adult, string Description);
public record StageDto(Guid Id, string Name);
public record EventDto(Guid Id, string Type, Guid ArtistId, DateTime Begin, DateTime End, Guid StageId);

public record FestivalUploadResultDto(
    List<ArtistDto> Artists,
    List<StageDto> Stages,
    List<EventDto> Events);

public record FestivalUploadErrorDto(string ErrorCode, string Message);
