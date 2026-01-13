using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebApp_Portfolio.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<ApplicationDbContext>();

// Add Razor Pages support (this is the primary routing for your portfolio)
builder.Services.AddRazorPages();

// Keep MVC for any legacy controllers (like the old HomeController)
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
 * ROUTING ORDER MATTERS!
 * 
 * Razor Pages are mapped first - they handle:
 * - /         -> Pages/Index.cshtml
 * - /About    -> Pages/About.cshtml
 * - /Projects -> Pages/Projects.cshtml
 * - /Blog     -> Pages/Blog.cshtml
 * - /Contact  -> Pages/Contact.cshtml
 * 
 * MVC routes are kept as fallback for the old controller
 */
app.MapRazorPages()
   .WithStaticAssets();

// Keep MVC routing as fallback (you can remove this later when fully migrated)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
