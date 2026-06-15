using System.Globalization;
using Firmeza.Infrastructure.Data;
using Firmeza.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

var culture = new CultureInfo("es-CO");
CultureInfo.DefaultThreadCurrentCulture = culture;
CultureInfo.DefaultThreadCurrentUICulture = culture;

builder.Services.AddFirmezaInfrastructure(builder.Configuration);
builder.Services.AddHttpClient();
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole(RoleNames.Administrator));
});
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/", "AdminOnly");
    options.Conventions.AllowAnonymousToFolder("/Account");
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();

await DatabaseSeeder.SeedAsync(app.Services);

app.Run();
