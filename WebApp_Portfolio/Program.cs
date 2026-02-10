using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Serilog.Events;
using Serilog.Sinks.Http;
using WebApp_Portfolio.Configuration;
using WebApp_Portfolio.Data;
using WebApp_Portfolio.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("appsettings.Secrets.json", optional: true, reloadOnChange: true);

// Configure Serilog for structured logging
var siemSettings = builder.Configuration.GetSection(SiemSettings.SectionName).Get<SiemSettings>() ?? new SiemSettings();

var loggerConfig = new LoggerConfiguration()
.ReadFrom.Configuration(builder.Configuration)
.Enrich.FromLogContext()
.Enrich.WithProperty("Application", "WebApp_Portfolio")
.Enrich.WithProperty("MachineName", Environment.MachineName);

// Add HTTP sink for SIEM if enabled and endpoint is configured
// Filter to only send security events (logs containing EventType property)
if (siemSettings.Enabled && !string.IsNullOrEmpty(siemSettings.EndpointUrl))
{
    loggerConfig.WriteTo.Conditional(
        condition: evt => evt.Properties.ContainsKey("EventType"),
        configureSink: sink => sink.Http(
            requestUri: siemSettings.EndpointUrl,
            queueLimitBytes: null,
            httpClient: new SiemHttpClient(Microsoft.Extensions.Options.Options.Create(siemSettings)),
            restrictedToMinimumLevel: siemSettings.MinimumSeverity switch
            {
                "Debug" => LogEventLevel.Debug,
                "Info" => LogEventLevel.Information,
                "Medium" => LogEventLevel.Warning,
                "High" => LogEventLevel.Error,
                "Critical" => LogEventLevel.Fatal,
                _ => LogEventLevel.Information
            }));
}

// Always log to console in development, file in production
loggerConfig.WriteTo.Console()
    .WriteTo.File(
        path: "logs/security-.log",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 30,
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}");

Log.Logger = loggerConfig.CreateLogger();

builder.Host.UseSerilog();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options => 
{
    options.SignIn.RequireConfirmedAccount = true;
    
    // Disable ASP.NET Identity lockout - we use progressive cooldowns instead
    // This prevents denial-of-service attacks where attackers lock out legitimate users
    options.Lockout.AllowedForNewUsers = false;
    options.Lockout.MaxFailedAccessAttempts = int.MaxValue; // Effectively disabled
    
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequiredLength = 8;
})
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("RequireAdminRole", policy => policy.RequireRole("Admin"));
});

builder.Services.AddScoped<ProjectService>();
builder.Services.AddScoped<BlogService>();
builder.Services.AddScoped<SkillService>();
builder.Services.AddScoped<ContactService>();
builder.Services.AddSingleton<MarkdownService>();

// Register reCAPTCHA service with HttpClient
builder.Services.AddHttpClient<RecaptchaService>();

// Register SIEM integration services (Serilog handles HTTP forwarding)
builder.Services.Configure<SiemSettings>(builder.Configuration.GetSection(SiemSettings.SectionName));
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ISecurityEventLogger, SecurityEventLogger>();

// Register login cooldown service (singleton for in-memory state)
builder.Services.AddSingleton<ILoginCooldownService, LoginCooldownService>();

builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/Admin", "RequireAdminRole");
        options.Conventions.AuthorizeFolder("/Identity/Account/Manage", "RequireAdminRole");
    });

    builder.Services.AddControllersWithViews();

    // Add health checks for Docker/Kubernetes
    builder.Services.AddHealthChecks()
        .AddDbContextCheck<ApplicationDbContext>("database");

    var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    
    var context = services.GetRequiredService<ApplicationDbContext>();
    if (context.Database.GetPendingMigrations().Any())
    {
        context.Database.Migrate();
    }
    
    await SeedAdminUserAsync(services);
}

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "DENY";
    context.Response.Headers["X-XSS-Protection"] = "1; mode=block";
    context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    context.Response.Headers["Permissions-Policy"] = "accelerometer=(), camera=(), geolocation=(), gyroscope=(), magnetometer=(), microphone=(), payment=(), usb=()";
    
    await next();
});

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// Serve static files with no-cache so browsers always revalidate after deployment
// Fingerprinted assets (via MapStaticAssets) get their own immutable cache headers
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        // Force browsers to revalidate on every request for non-fingerprinted files
        // This ensures updated PDFs, images, etc. are fetched after deployment
        ctx.Context.Response.Headers.Append("Cache-Control", "no-cache");
    }
});

app.MapStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

app.MapControllers();

// Health check endpoint for Docker/Kubernetes
app.MapHealthChecks("/health");

app.Run();

static async Task SeedAdminUserAsync(IServiceProvider serviceProvider)
{
    var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
    var configuration = serviceProvider.GetRequiredService<IConfiguration>();

    const string adminRole = "Admin";
    if (!await roleManager.RoleExistsAsync(adminRole))
    {
        await roleManager.CreateAsync(new IdentityRole(adminRole));
    }

    string? adminEmail = configuration["AdminCredentials:Email"];
    string? adminPassword = configuration["AdminCredentials:Password"];

    if (string.IsNullOrEmpty(adminEmail) || string.IsNullOrEmpty(adminPassword))
    {
        return;
    }

    var adminUser = await userManager.FindByEmailAsync(adminEmail);
    if (adminUser == null)
    {
        adminUser = new IdentityUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(adminUser, adminPassword);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(adminUser, adminRole);
        }
    }
    else if (!await userManager.IsInRoleAsync(adminUser, adminRole))
    {
        await userManager.AddToRoleAsync(adminUser, adminRole);
    }
}