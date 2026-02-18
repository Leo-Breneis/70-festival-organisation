using AppServices;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
{
    Args = args,
    ContentRootPath = AppContext.BaseDirectory
});

ConfigureServices(builder.Services, builder.Configuration);
var host = builder.Build();

// TODO: Implement the importer
// - Read a JSON file (path from args[0]) containing a list of artists and their events
// - Deserialize the JSON into DTOs
// - For each artist: check for duplicates, create if new
// - For each event: validate against IFestivalLogic rules, create stages if needed
// - Handle duplicates gracefully and ensure data integrity
Console.WriteLine("Importer not yet implemented. Provide the path to a JSON file as argument.");

static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
{
    var path = configuration["Database:path"] ?? throw new InvalidOperationException("Database path not configured.");
    var fileName = configuration["Database:fileName"] ?? throw new InvalidOperationException("Database file name not configured.");
    var connectionString = $"Data Source={path}/{fileName}";

    services.AddDbContext<ApplicationDataContext>(options =>
        options.UseSqlite(connectionString));
        
    services.AddScoped<IFestivalLogic, FestivalLogic>();
}
