using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Mushroom_Finder.Api;
using Mushroom_Finder.Data;
using Mushroom_Finder.Models;
using Mushroom_Finder.Services;
using MySqlConnector;

var builder = WebApplication.CreateBuilder(args);

var requireConfirmedAccount = builder.Environment.IsDevelopment()
    ? false
    : builder.Configuration.GetValue("Authentication:RequireConfirmedAccount", true);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = requireConfirmedAccount;
    options.User.RequireUniqueEmail = true;
})
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddSingleton<IMushroomCatalog, InMemoryMushroomCatalog>();
builder.Services.AddHttpClient<GbifService>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(10);
});
builder.Services.AddHttpClient<OpenMeteoService>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(10);
});
builder.Services.AddRazorPages();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();
app.MapForumApiEndpoints();

app.MapGet("/api/mushrooms", async (IConfiguration config, IWebHostEnvironment env) =>
{
    var rawConn = Environment.GetEnvironmentVariable("MYSQLCONNSTR_localdb")
                  ?? config["MYSQLCONNSTR_localdb"]
                  ?? config.GetConnectionString("MySqlConnection");

    if (!string.IsNullOrWhiteSpace(rawConn))
    {
        var connStr = NormalizeMySqlConnectionString(rawConn);
        var mushrooms = new List<MushroomSpecies>();

        await using var conn = new MySqlConnection(connStr);
        await conn.OpenAsync();

        const string sql = """
            SELECT id, scientific_name, common_name, slug, image_url,
                   regions, states, seasons, author, author_url,
                   source, source_url, license, license_url, attribution_text,
                   edibility, information, average_width, cap_shape, color,
                   gill_attachment, average_height, stem_root_type, habitat
            FROM mushroom_species
            ORDER BY id;
            """;

        await using var cmd = new MySqlCommand(sql, conn);
        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            mushrooms.Add(new MushroomSpecies
            {
                Id = reader.GetInt32(0),
                ScientificName = reader.IsDBNull(1) ? null : reader.GetString(1),
                CommonName = reader.IsDBNull(2) ? null : reader.GetString(2),
                Slug = reader.IsDBNull(3) ? null : reader.GetString(3),
                ImageUrl = reader.IsDBNull(4) ? null : reader.GetString(4),
                Regions = reader.IsDBNull(5) ? null : reader.GetString(5),
                States = reader.IsDBNull(6) ? null : reader.GetString(6),
                Seasons = reader.IsDBNull(7) ? null : reader.GetString(7),
                Author = reader.IsDBNull(8) ? null : reader.GetString(8),
                AuthorUrl = reader.IsDBNull(9) ? null : reader.GetString(9),
                Source = reader.IsDBNull(10) ? null : reader.GetString(10),
                SourceUrl = reader.IsDBNull(11) ? null : reader.GetString(11),
                License = reader.IsDBNull(12) ? null : reader.GetString(12),
                LicenseUrl = reader.IsDBNull(13) ? null : reader.GetString(13),
                AttributionText = reader.IsDBNull(14) ? null : reader.GetString(14),
                Edibility = reader.IsDBNull(15) ? null : reader.GetString(15),
                Information = reader.IsDBNull(16) ? null : reader.GetString(16),
                AverageWidth = reader.IsDBNull(17) ? null : reader.GetString(17),
                CapShape = reader.IsDBNull(18) ? null : reader.GetString(18),
                Color = reader.IsDBNull(19) ? null : reader.GetString(19),
                GillAttachment = reader.IsDBNull(20) ? null : reader.GetString(20),
                AverageHeight = reader.IsDBNull(21) ? null : reader.GetString(21),
                StemRootType = reader.IsDBNull(22) ? null : reader.GetString(22),
                Habitat = reader.IsDBNull(23) ? null : reader.GetString(23)
            });
        }

        return Results.Json(mushrooms);
    }

    var jsonPath = Path.Combine(env.ContentRootPath, "mushrooms.json");
    if (File.Exists(jsonPath))
    {
        var json = await File.ReadAllTextAsync(jsonPath);
        return Results.Content(json, "application/json");
    }

    return Results.NotFound(new { error = "No MySQL connection string or mushrooms.json found." });
});

app.Run();

static string NormalizeMySqlConnectionString(string raw)
{
    if (raw.Contains("Server=", StringComparison.OrdinalIgnoreCase) ||
        raw.Contains("Host=", StringComparison.OrdinalIgnoreCase))
    {
        return raw;
    }

    var parts = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    foreach (var pair in raw.Split(';', StringSplitOptions.RemoveEmptyEntries))
    {
        var eqIndex = pair.IndexOf('=');
        if (eqIndex > 0)
        {
            parts[pair[..eqIndex].Trim()] = pair[(eqIndex + 1)..].Trim();
        }
    }

    var dataSource = parts.GetValueOrDefault("Data Source", "127.0.0.1");
    var host = dataSource;
    uint port = 3306;

    var colonIndex = dataSource.LastIndexOf(':');
    if (colonIndex > 0 && uint.TryParse(dataSource[(colonIndex + 1)..], out var parsedPort))
    {
        host = dataSource[..colonIndex];
        port = parsedPort;
    }

    return new MySqlConnectionStringBuilder
    {
        Server = host,
        Port = port,
        Database = parts.GetValueOrDefault("Database", "localdb"),
        UserID = parts.GetValueOrDefault("User ID", parts.GetValueOrDefault("Uid", "")),
        Password = parts.GetValueOrDefault("Password", parts.GetValueOrDefault("Pwd", ""))
    }.ConnectionString;
}

public partial class Program
{
}