using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebApp_Portfolio.Data;
using WebApp_Portfolio.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<ApplicationDbContext>();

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
builder.Services.AddRazorPages();

// MVC is still needed for Identity UI (login/register pages use MVC under the hood)
builder.Services.AddControllersWithViews();

var app = builder.Build();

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
