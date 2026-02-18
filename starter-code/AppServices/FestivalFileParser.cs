using System.Text.Json;
using System.Text.Json.Serialization;

namespace AppServices;

/// <summary>
/// Interface for parsing a festival data file
/// </summary>
public interface IFestivalFileParser
{
    /// <summary>
    /// Parses festival JSON file content into a <see cref="FestivalImportData"/> object
    /// </summary>
    /// <param name="jsonContent">Festival file content as JSON string</param>
    /// <returns>Parsed <see cref="FestivalImportData"/> object</returns>
    FestivalImportData ParseFestivalData(string jsonContent);
}

// ── Domain models for parsed (non-entity) data ──────────────────────────

public record ParsedArtist(string Name, bool Adult, string Description);

public record ParsedEvent(
    string Type,
    string ArtistName,
    string StageName,
    DateTime Begin,
    DateTime End);

public record FestivalImportData(
    IReadOnlyList<ParsedArtist> Artists,
    IReadOnlyList<ParsedEvent> Events);

// ── Error handling ──────────────────────────────────────────────────────

public enum FestivalParseError
{
    EmptyFile,
    InvalidJson,
    MissingArtistsArray,
    MissingEventsArray,
    EmptyArtistName,
    InvalidEventType,
    EmptyEventArtistName,
    EmptyEventStageName,
    InvalidEventBeginFormat,
    InvalidEventEndFormat,
    EventBeginAfterEnd
}

public class FestivalParseException(FestivalParseError errorCode)
    : Exception(ErrorMessages.TryGetValue(errorCode, out var message) ? message : "Unknown parsing error.")
{
    private static readonly Dictionary<FestivalParseError, string> ErrorMessages = new()
    {
        { FestivalParseError.EmptyFile, "The festival data file is empty." },
        { FestivalParseError.InvalidJson, "The file does not contain valid JSON." },
        { FestivalParseError.MissingArtistsArray, "The JSON must contain an 'artists' array." },
        { FestivalParseError.MissingEventsArray, "The JSON must contain an 'events' array." },
        { FestivalParseError.EmptyArtistName, "An artist has an empty or missing name." },
        { FestivalParseError.InvalidEventType, "Event type must be 'soundcheck', 'performance', or 'featuring-performance'." },
        { FestivalParseError.EmptyEventArtistName, "An event has an empty or missing artist name." },
        { FestivalParseError.EmptyEventStageName, "An event has an empty or missing stage name." },
        { FestivalParseError.InvalidEventBeginFormat, "Invalid begin date/time format in an event." },
        { FestivalParseError.InvalidEventEndFormat, "Invalid end date/time format in an event." },
        { FestivalParseError.EventBeginAfterEnd, "An event's begin time is after its end time." }
    };

    public FestivalParseError ErrorCode { get; } = errorCode;
}

// ── JSON DTOs ───────────────────────────────────────────────────────────

internal class FestivalJsonRoot
{
    [JsonPropertyName("artists")]
    public List<ArtistJson>? Artists { get; set; }

    [JsonPropertyName("events")]
    public List<EventJson>? Events { get; set; }
}

internal class ArtistJson
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("adult")]
    public bool Adult { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }
}

internal class EventJson
{
    [JsonPropertyName("type")]
    public string? Type { get; set; }

    [JsonPropertyName("artistName")]
    public string? ArtistName { get; set; }

    [JsonPropertyName("stageName")]
    public string? StageName { get; set; }

    [JsonPropertyName("begin")]
    public string? Begin { get; set; }

    [JsonPropertyName("end")]
    public string? End { get; set; }
}

// ── Implementation ──────────────────────────────────────────────────────

/// <summary>
/// Implementation for parsing JSON content into festival domain objects
/// </summary>
public class FestivalFileParser : IFestivalFileParser
{
    private static readonly HashSet<string> ValidEventTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "soundcheck", "performance", "featuring-performance"
    };

    public FestivalImportData ParseFestivalData(string jsonContent)
    {
        if (string.IsNullOrWhiteSpace(jsonContent))
        {
            throw new FestivalParseException(FestivalParseError.EmptyFile);
        }

        FestivalJsonRoot root;
        try
        {
            root = JsonSerializer.Deserialize<FestivalJsonRoot>(jsonContent,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                ?? throw new FestivalParseException(FestivalParseError.InvalidJson);
        }
        catch (JsonException)
        {
            throw new FestivalParseException(FestivalParseError.InvalidJson);
        }

        if (root.Artists is null)
        {
            throw new FestivalParseException(FestivalParseError.MissingArtistsArray);
        }

        if (root.Events is null)
        {
            throw new FestivalParseException(FestivalParseError.MissingEventsArray);
        }

        var artists = ParseArtists(root.Artists);
        var events = ParseEvents(root.Events);

        return new FestivalImportData(artists, events);
    }

    private static List<ParsedArtist> ParseArtists(List<ArtistJson> artistJsons)
    {
        var artists = new List<ParsedArtist>();
        foreach (var a in artistJsons)
        {
            if (string.IsNullOrWhiteSpace(a.Name))
            {
                throw new FestivalParseException(FestivalParseError.EmptyArtistName);
            }

            artists.Add(new ParsedArtist(a.Name.Trim(), a.Adult, a.Description?.Trim() ?? string.Empty));
        }

        return artists;
    }

    private static List<ParsedEvent> ParseEvents(List<EventJson> eventJsons)
    {
        var events = new List<ParsedEvent>();
        foreach (var e in eventJsons)
        {
            if (string.IsNullOrWhiteSpace(e.Type) || !ValidEventTypes.Contains(e.Type))
            {
                throw new FestivalParseException(FestivalParseError.InvalidEventType);
            }

            if (string.IsNullOrWhiteSpace(e.ArtistName))
            {
                throw new FestivalParseException(FestivalParseError.EmptyEventArtistName);
            }

            if (string.IsNullOrWhiteSpace(e.StageName))
            {
                throw new FestivalParseException(FestivalParseError.EmptyEventStageName);
            }

            if (!DateTime.TryParse(e.Begin, out var begin))
            {
                throw new FestivalParseException(FestivalParseError.InvalidEventBeginFormat);
            }

            if (!DateTime.TryParse(e.End, out var end))
            {
                throw new FestivalParseException(FestivalParseError.InvalidEventEndFormat);
            }

            if (begin >= end)
            {
                throw new FestivalParseException(FestivalParseError.EventBeginAfterEnd);
            }

            events.Add(new ParsedEvent(e.Type.ToLower(), e.ArtistName.Trim(), e.StageName.Trim(), begin, end));
        }

        return events;
    }
}
