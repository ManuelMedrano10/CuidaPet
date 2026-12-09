using System.Globalization;
using CuidapetApp.Data;
using CuidapetApp.Data.Context;
using CuidapetApp.Data.Entities;
using CuidapetApp.Data.Entities.Settings;
using CuidapetApp.Data.Interfaces;
using CuidapetApp.Data.Seed;
using CuidapetApp.Web.Common;
using CuidapetApp.Web.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

var appSettings = builder.Configuration.GetSection("AppSettings").Get<AppSettings>() ?? new AppSettings();

builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();

builder.Services.AddDataServices(builder.Configuration);
builder.Services.AddPersistence();

builder.Services.AddScoped<ICurrentUser, HttpContextCurrentUser>();
builder.Services.AddScoped<IUserSessionManager, CookieUserSessionManager>();

// HU-001: revisión periódica de recordatorios de tratamientos continuos (WhatsApp).
builder.Services.AddHostedService<RecordatoriosBackgroundService>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
{
    options.Cookie.Name = "Cuidapet.Session";
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;

    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.ReturnUrlParameter = "returnUrl";

    options.ExpireTimeSpan = TimeSpan.FromMinutes(appSettings.SessionMinutes);
    options.SlidingExpiration = true;

    options.Events.OnValidatePrincipal = SessionValidation.ValidateAsync;
});

builder.Services.AddAuthorization();

var app = builder.Build();

await InitializeDatabaseAsync(app);

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

var culture = new CultureInfo("es-DO");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(culture),
    SupportedCultures = [culture],
    SupportedUICultures = [culture]
});

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Tutores}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();

static async Task InitializeDatabaseAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();

    try
    {
        var context = services.GetRequiredService<CuidapetContext>();
        await context.Database.EnsureCreatedAsync();

        var settings = services.GetRequiredService<IOptions<AppSettings>>().Value;

        await DefaultClinica.SeedAsync(
            services.GetRequiredService<IGenericRepository<Clinica, int>>(),
            services.GetRequiredService<IUserRepository>(),
            settings,
            logger);

        if (settings.SeedDatosDemo && app.Environment.IsDevelopment())
        {
            await DatosDemo.SeedAsync(context, settings, logger);
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Ocurrió un error al inicializar la base de datos.");
    }
}

public partial class Program;
