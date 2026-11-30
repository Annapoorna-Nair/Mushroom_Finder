using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Mushroom_Finder.Api;
using Mushroom_Finder.Data;
using Mushroom_Finder.Services;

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

app.Run();

public partial class Program
{
}
