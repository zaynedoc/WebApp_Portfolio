using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebApp_Portfolio.Data;
using WebApp_Portfolio.Services;

var builder = WebApplication.CreateBuilder(args);

// Load secrets configuration (gitignored file for sensitive data)
builder.Configuration.AddJsonFile("appsettings.Secrets.json", optional: true, reloadOnChange: true);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Configure Identity with Roles support
builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddRoles<IdentityRole>()  // Add role support
    .AddEntityFrameworkStores<ApplicationDbContext>();

// Configure authorization policies
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("RequireAdminRole", policy => policy.RequireRole("Admin"));
});

/*
 * REGISTER CUSTOM SERVICES
 * 
 * AddScoped means: Create a new instance for each HTTP request.
 * - Same instance is reused within a single request
 * - New instance for each new request
 * 
 * This is the standard lifetime for database-related services.
 * 
 * HOW DEPENDENCY INJECTION WORKS:
 * 1. You register the service here
 * 2. Pages/services request it via constructor: public IndexModel(ProjectService projectService)
 * 3. ASP.NET Core automatically provides the instance
 */
builder.Services.AddScoped<ProjectService>();
builder.Services.AddScoped<BlogService>();
builder.Services.AddScoped<SkillService>();
builder.Services.AddScoped<ContactService>();

// Add Razor Pages support (this is the primary routing formy portfolio)
builder.Services.AddRazorPages(options =>
{
    // Require Admin role for all pages under /Admin
    options.Conventions.AuthorizeFolder("/Admin", "RequireAdminRole");
});

// MVC is still needed for Identity UI (login/register pages use MVC under the hood)
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Apply pending migrations automatically (useful for Azure deployment)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    
    // Apply migrations
    var context = services.GetRequiredService<ApplicationDbContext>();
    if (context.Database.GetPendingMigrations().Any())
    {
        context.Database.Migrate();
    }
    
    // Seed admin user
    await SeedAdminUserAsync(services);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();  // Add authentication middleware
app.UseAuthorization();

app.MapStaticAssets();

/*
 * ROUTING - RAZOR PAGES ONLY
 * 
 * My portfolio uses Razor Pages for all main pages:
 * - /         -> Pages/Index.cshtml (Home)
 * - /About    -> Pages/About.cshtml
 * - /Projects -> Pages/Projects.cshtml
 * - /Blog     -> Pages/Blog.cshtml
 * - /Contact  -> Pages/Contact.cshtml
 * 
 * Identity pages (login, register) are handled by ASP.NET Core Identity
 * which uses its own area-based routing.
 */
app.MapRazorPages()
   .WithStaticAssets();

// Map controllers for Identity UI (required for login/register functionality)
// This doesn't set a default route, so it won't conflict with Razor Pages
app.MapControllers();

app.Run();

/// <summary>
/// Seeds the Admin role and creates an admin user if they don't exist.
/// </summary>
static async Task SeedAdminUserAsync(IServiceProvider serviceProvider)
{
    var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
    var configuration = serviceProvider.GetRequiredService<IConfiguration>();

    // Create Admin role if it doesn't exist
    const string adminRole = "Admin";
    if (!await roleManager.RoleExistsAsync(adminRole))
    {
        await roleManager.CreateAsync(new IdentityRole(adminRole));
    }

    // Get credentials from configuration (appsettings.Secrets.json)
    // If not configured, skip admin user creation
    string? adminEmail = configuration["AdminCredentials:Email"];
    string? adminPassword = configuration["AdminCredentials:Password"];

    if (string.IsNullOrEmpty(adminEmail) || string.IsNullOrEmpty(adminPassword))
    {
        // No credentials configured - skip admin creation
        // This is expected when appsettings.Secrets.json is not present (e.g., fresh clone)
        return;
    }

    var adminUser = await userManager.FindByEmailAsync(adminEmail);
    if (adminUser == null)
    {
        adminUser = new IdentityUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true  // Skip email confirmation for admin
        };

        var result = await userManager.CreateAsync(adminUser, adminPassword);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(adminUser, adminRole);
        }
    }
    else if (!await userManager.IsInRoleAsync(adminUser, adminRole))
    {
        // Ensure existing user has Admin role
        await userManager.AddToRoleAsync(adminUser, adminRole);
    }
}