# WebApp_Portfolio - Complete Architecture Documentation

> **Version**: 1.2  
> **Framework**: ASP.NET Core 10.0 (Razor Pages)  
> **Database**: Azure SQL / SQL Server  
> **Last Updated**: 2025

---

## How to Read This Document

### Term Definitions
Throughout this document, you'll see definition boxes like this:

> **DEFINITION: Example Term**  
> A brief explanation of what this term means.

### External Interaction Diagrams
When code interacts with external systems (databases, APIs), you'll see flow diagrams:

```
+---------------+         +------------------+
|   Your Code   | ------> |  External API    |
+---------------+         +------------------+
```

### Code Explanation Boxes
Complex code snippets include inline explanations marked with `<--`.

---

## Table of Contents

1. [High-Level Architecture](#high-level-architecture)
2. [Project Structure](#project-structure)
3. [Architectural Components](#architectural-components)
   - [Application Entry Point](#application-entry-point-programcs)
   - [Dependency Injection & Services](#dependency-injection--services)
   - [Database Layer](#database-layer)
   - [Authentication & Authorization](#authentication--authorization)
4. [Data Models](#data-models)
5. [Services Layer](#services-layer)
6. [Pages & Views](#pages--views)
   - [Public Pages](#public-pages)
   - [Admin Pages](#admin-pages)
   - [Identity Pages](#identity-pages-authentication)
7. [Database Configuration (Azure SQL)](#database-configuration-azure-sql)
8. [Docker & Deployment](#docker--deployment)
9. [Security Features](#security-features)
10. [Configuration Files](#configuration-files)
11. [Frontend Architecture](#frontend-architecture)
12. [Complete Function Reference](#complete-function-reference)

---

## High-Level Architecture

The following diagram shows how every major component relates to each other at
runtime. Read it top-to-bottom: a browser request enters at the top, flows
through the middleware pipeline, hits a Razor Page, which calls a Service, which
talks to the database. Security events are emitted along the way.

```
                          +-------------------------+
                          |     Browser / Client     |
                          +------------+------------+
                                       |
                              HTTPS request / response
                                       |
                                       v
+----------------------------------------------------------------------+
|                         ASP.NET Core Pipeline                        |
|                                                                      |
|  +--------------------+  +------------------+  +------------------+  |
|  | Security Headers   |->| Authentication   |->| Authorization    |  |
|  | Middleware         |  | (cookie check)   |  | (role check)     |  |
|  +--------------------+  +------------------+  +------------------+  |
|                                                         |            |
+----------------------------------------------------------------------+
                                                          |
                          +-------------------------------+
                          |
            +-------------+-------------+
            |                           |
  +---------v---------+     +-----------v-----------+
  |   Public Pages    |     |     Admin Pages       |
  | (Index, Blog,     |     | (Blog CRUD, Projects  |
  |  About, Contact)  |     |  CRUD, Skills CRUD,   |
  |                   |     |  Mail inbox)          |
  +--------+----------+     +----------+-----------+
           |                            |
           +-------------+--------------+
                         |
                         v
          +--------------+--------------+
          |        Services Layer       |
          |                             |
          |  BlogService                |
          |  ProjectService             |
          |  SkillService               |
          |  ContactService             |
          |  MarkdownService            |
          |  RecaptchaService           |
          |  LoginCooldownService       |
          |  SecurityEventLogger        |
          +--------------+--------------+
                         |
              +----------+----------+
              |                     |
    +---------v---------+   +------v--------+
    | ApplicationDb-    |   | External APIs |
    | Context (EF Core) |   | (Google       |
    |                   |   |  reCAPTCHA)   |
    +---------+---------+   +---------------+
              |
    +---------v---------+
    |   SQL Server /    |
    |   Azure SQL       |
    |                   |
    | - AspNetUsers     |
    | - AspNetRoles     |
    | - Projects        |
    | - BlogPosts       |
    | - Skills          |
    | - ContactMessages |
    +-------------------+
```

### Request Lifecycle (condensed)

```
Browser --[ GET /Blog ]-->  Kestrel
                              |
    Security Headers added    |
    Cookie validated          |   <-- middleware pipeline
    Role checked              |
                              v
                        Blog.cshtml.cs
                          OnGetAsync()
                              |
                              v
                        BlogService
                          .GetPublishedPostsAsync()
                              |
                              v
                    EF Core LINQ -> SQL
                     SELECT * FROM BlogPosts
                     WHERE IsPublished = 1
                              |
                              v
                    List<BlogPost> returned
                              |
                              v
                        Blog.cshtml
                    Razor renders HTML
                              |
                              v
                    HTML sent to browser
```

---

## Project Structure

```
WebApp_Portfolio/
|-- Areas/
|   +-- Identity/                    # ASP.NET Core Identity UI scaffolding
|       +-- Pages/
|           +-- Account/
|               |-- Login.cshtml.cs           # Login with cooldown & reCAPTCHA
|               |-- LoginWith2fa.cshtml.cs    # Two-factor authentication
|               +-- Manage/
|                   |-- ChangePassword.cshtml.cs
|                   |-- EnableAuthenticator.cshtml.cs
|                   |-- Disable2fa.cshtml.cs
|                   +-- GenerateRecoveryCodes.cshtml.cs
|-- Configuration/
|   +-- SiemSettings.cs              # SIEM integration settings (excluded)
|-- Data/
|   |-- ApplicationDbContext.cs      # EF Core DbContext
|   +-- Migrations/                  # Database migrations
|-- Models/
|   |-- BlogPost.cs                  # Blog post entity
|   |-- ContactMessage.cs           # Contact form submissions
|   |-- Project.cs                   # Portfolio projects
|   |-- Skill.cs                     # Skills/technologies
|   +-- SecurityEvent.cs            # Security event logging (excluded)
|-- Pages/
|   |-- Index.cshtml(.cs)            # Home page
|   |-- About.cshtml(.cs)            # About page
|   |-- Blog.cshtml(.cs)             # Blog listing
|   |-- BlogPost.cshtml(.cs)         # Individual blog post
|   |-- Contact.cshtml(.cs)          # Contact form
|   |-- Error.cshtml(.cs)            # Error handling page
|   |-- Admin/
|   |   |-- Index.cshtml(.cs)        # Admin dashboard
|   |   |-- Blog/                    # Blog CRUD operations
|   |   |-- Projects/                # Project CRUD operations
|   |   |-- Skills/                  # Skill CRUD operations
|   |   +-- Mail/                    # Contact message management
|   +-- Shared/
|       |-- _Layout.cshtml           # Main layout template
|       |-- _Sidebar.cshtml          # Navigation sidebar
|       +-- _GotQuestions.cshtml     # Contact CTA partial
|-- Services/
|   |-- BlogService.cs               # Blog data access
|   |-- ProjectService.cs            # Project data access
|   |-- SkillService.cs              # Skill data access
|   |-- ContactService.cs            # Contact message data access
|   |-- MarkdownService.cs           # Markdown to HTML conversion
|   |-- RecaptchaService.cs          # Google reCAPTCHA validation
|   |-- ILoginCooldownService.cs     # Cooldown interface
|   +-- LoginCooldownService.cs      # Progressive login rate limiting
|-- wwwroot/
|   |-- css/site.css                 # Main stylesheet
|   |-- js/
|   |   |-- site.js                  # Main JavaScript
|   |   +-- squares-background.js    # Animated background
|   +-- images/                      # Static images
|-- Program.cs                       # Application entry point
|-- appsettings.json                 # Base configuration
|-- appsettings.Development.json     # Dev environment config
|-- appsettings.Secrets.json         # Secrets (gitignored)
|-- Dockerfile                       # Docker build instructions
+-- docker-compose.yml               # Multi-container orchestration
```

---

## Architectural Components

### Application Entry Point (`Program.cs`)

> **DEFINITION: Entry Point**  
> The first code that runs when your application starts. In ASP.NET Core, `Program.cs` configures all services, middleware, and settings before the app begins accepting requests.

The `Program.cs` file is the heart of the application, handling all startup configuration:

#### 1. Configuration Loading

> **DEFINITION: Configuration**  
> Settings that control how your app behaves (database connections, API keys, feature flags). Stored in JSON files and can be overridden by environment variables in production.

```csharp
var builder = WebApplication.CreateBuilder(args);  // <-- Creates the app builder with default settings
builder.Configuration.AddJsonFile("appsettings.Secrets.json", optional: true, reloadOnChange: true);
                                                   // <-- Loads additional config file (gitignored for secrets)
```

**Configuration Loading Flow:**
```
+----------------------------------------------------------------------+
|                   CONFIGURATION LOADING ORDER                        |
|                (Later sources override earlier ones)                 |
+----------------------------------------------------------------------+
|                                                                      |
|   +------------------------+                                         |
|   |  appsettings.json      | -----> Base settings (committed to Git) |
|   +------------------------+                                         |
|              |                                                       |
|              v                                                       |
|   +------------------------------+                                   |
|   | appsettings.Development.json | -----> Dev-specific overrides     |
|   +------------------------------+                                   |
|              |                                                       |
|              v                                                       |
|   +----------------------------+                                     |
|   | appsettings.Secrets.json   | -----> Local secrets (gitignored)   |
|   +----------------------------+                                     |
|              |                                                       |
|              v                                                       |
|   +------------------------+                                         |
|   | Environment Variables  | -----> Docker/Azure overrides (highest) |
|   +------------------------+                                         |
|                                                                      |
+----------------------------------------------------------------------+
```

The application loads configuration in this order:
1. `appsettings.json` - Base settings
2. `appsettings.{Environment}.json` - Environment-specific
3. `appsettings.Secrets.json` - Local secrets (gitignored)
4. Environment variables - For Docker/production

#### 2. Serilog Configuration

> **DEFINITION: Serilog**  
> A popular .NET logging library that supports "structured logging" -- logs that include machine-readable data (like `UserId=123`) alongside human-readable messages.

> **DEFINITION: Structured Logging**  
> Instead of logging plain text like `"User 123 logged in"`, structured logging captures data as properties: `{Event: "Login", UserId: 123}`. This makes logs searchable and analyzable.

Serilog is configured for structured logging with multiple sinks:

```csharp
var loggerConfig = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)  // <-- Load settings from appsettings.json
    .Enrich.FromLogContext()                        // <-- Add context data to every log
    .Enrich.WithProperty("Application", "WebApp_Portfolio")  // <-- Tag all logs with app name
    .Enrich.WithProperty("MachineName", Environment.MachineName);  // <-- Tag with server name
```

**Logging Output Flow:**
```
+----------------+     +------------------------------------------------------+
|   Your Code    |     |                       SERILOG                         |
|                |     |  +--------------+   +------------------------------+  |
| _logger.Log    |---->|  |   Enrich     |-->|       Output Sinks           |  |
|   ("...")      |     |  | (add props)  |   |  +---------+  +------------+ |  |
|                |     |  +--------------+   |  | Console |  | File       | |  |
+----------------+     |                     |  |         |  | (daily)    | |  |
                       |                     |  +---------+  +------------+ |  |
                       |                     +------------------------------+  |
                       +------------------------------------------------------+
                                                  |              |
                                                  v              v
                                            +----------+  +-----------------+
                                            | Terminal  |  | logs/security-  |
                                            |  Output   |  |   YYYY-MM-DD    |
                                            +----------+  |     .log        |
                                                          +-----------------+
```

**Log Outputs:**
- **Console**: Always enabled for development
- **File**: Rolling daily logs in `logs/security-.log` with 30-day retention

#### 3. Database Connection

> **DEFINITION: DbContext**  
> The main class that coordinates Entity Framework functionality for your data. It represents a session with the database and is used to query and save data.

> **DEFINITION: Connection String**  
> A text string containing information needed to connect to a database: server address, database name, credentials, and other options.

```csharp
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
                                            // <-- Reads from appsettings.json > ConnectionStrings > DefaultConnection

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));  // <-- Registers DbContext with SQL Server provider
```

**Database Connection Flow:**
```
+-----------------------------------------------------------------------+
|                      DATABASE CONNECTION FLOW                         |
+-----------------------------------------------------------------------+
|                                                                       |
|  +-------------------+    +--------------------+    +---------------+ |
|  |  Your C# Code     |    | Entity Framework   |    | SQL Server  | |
|  |                    |    |      Core          |    | / Azure SQL | |
|  |  _context          |    |                    |    |             | |
|  |   .Projects        |--->| Translates to SQL  |--->| SELECT *    | |
|  |   .ToListAsync()   |    | Opens connection   |    | FROM        | |
|  |                    |<---| Maps results       |<---| Projects    | |
|  |  List<Project>     |    | to C# objects      |    |             | |
|  +-------------------+    +--------------------+    +---------------+ |
|                                    |                       |          |
|                                    |  Connection String    |          |
|                                    +-----------------------+          |
|                                                                       |
+-----------------------------------------------------------------------+
```

Uses SQL Server provider for Entity Framework Core, compatible with:
- LocalDB (development)
- Azure SQL (production)
- SQL Server container (Docker)

#### 4. ASP.NET Core Identity Configuration

> **DEFINITION: ASP.NET Core Identity**  
> A membership system that adds login functionality to your app. Handles user accounts, passwords, roles, claims, tokens, email confirmation, and more out of the box.

> **DEFINITION: IdentityUser**  
> The default class representing a user in ASP.NET Core Identity. Contains properties like `Email`, `PasswordHash`, `TwoFactorEnabled`, etc.

```csharp
builder.Services.AddDefaultIdentity<IdentityUser>(options => 
{
    options.SignIn.RequireConfirmedAccount = true;  // <-- Users must confirm email before login
    
    // Lockout disabled - using progressive cooldowns instead
    options.Lockout.AllowedForNewUsers = false;     // <-- Don't lock out new users
    options.Lockout.MaxFailedAccessAttempts = int.MaxValue;  // <-- Effectively disables lockout
    
    // Password requirements
    options.Password.RequireDigit = true;           // <-- Must contain 0-9
    options.Password.RequireLowercase = true;       // <-- Must contain a-z
    options.Password.RequireUppercase = true;       // <-- Must contain A-Z
    options.Password.RequireNonAlphanumeric = true; // <-- Must contain !@#$%^&* etc.
    options.Password.RequiredLength = 8;            // <-- Minimum 8 characters
})
    .AddRoles<IdentityRole>()                       // <-- Enable role-based authorization
    .AddEntityFrameworkStores<ApplicationDbContext>(); // <-- Store users in our database
```

**Identity Data Storage:**
```
+----------------------------------------------------------------------+
|                   IDENTITY TABLES IN DATABASE                        |
+----------------------------------------------------------------------+
|                                                                      |
|   +------------------+   +-----------------+   +------------------+  |
|   |   AspNetUsers    |   |  AspNetRoles    |   | AspNetUserRoles  |  |
|   +------------------+   +-----------------+   +------------------+  |
|   | Id               |   | Id              |   | UserId           |--+
|   | Email            |-->| Name ("Admin")  |-->| RoleId           |  |
|   | PasswordHash     |   | NormalizedName  |   +------------------+  |
|   | TwoFactorEnabled |   +-----------------+                         |
|   | EmailConfirmed   |                        Links users to roles   |
|   +------------------+                                               |
|                                                                      |
|   Created automatically by Identity when you run migrations          |
|                                                                      |
+----------------------------------------------------------------------+
```

**Key Design Decision**: Account lockout is disabled in favor of progressive cooldowns to prevent denial-of-service attacks where attackers intentionally lock out legitimate users.

#### 5. Authorization Policies

> **DEFINITION: Authorization**  
> The process of determining what an authenticated user is allowed to do. Different from authentication (proving who you are), authorization controls access to resources.

> **DEFINITION: Policy**  
> A named set of requirements that must be met for access. For example, "RequireAdminRole" policy requires the user to have the "Admin" role.

```csharp
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("RequireAdminRole", policy => policy.RequireRole("Admin"));
});         // <-- Creates a policy named "RequireAdminRole" that checks for Admin role

builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/Admin", "RequireAdminRole");
                        // <-- All pages under /Admin require the policy above
    options.Conventions.AuthorizeFolder("/Identity/Account/Manage", "RequireAdminRole");
                        // <-- Account management also requires Admin (single-user site)
});
```

**Authorization Flow:**
```
+-----------------------------------------------------------------------+
|                        AUTHORIZATION CHECK                            |
+-----------------------------------------------------------------------+
|                                                                       |
|   User requests:  /Admin/Blog/Create                                  |
|                          |                                            |
|                          v                                            |
|            +--------------------------+                               |
|            | Is user authenticated?   |                               |
|            +--------------------------+                               |
|                    /            \                                     |
|                  NO              YES                                  |
|                  |                |                                   |
|                  v                v                                   |
|  +------------------+   +------------------------+                   |
|  | Redirect to      |   | Does user have         |                   |
|  | /Identity/       |   | "Admin" role?          |                   |
|  | Account/Login    |   +------------------------+                   |
|  +------------------+          /            \                        |
|                              NO              YES                     |
|                              |                |                      |
|                              v                v                      |
|                        +---------+     +--------------+              |
|                        |   403   |     |    Access    |              |
|                        | Forbid  |     |   Granted    |              |
|                        +---------+     +--------------+              |
|                                                                       |
+-----------------------------------------------------------------------+
```

#### 6. Admin User Seeding

> **DEFINITION: Seeding**  
> The process of populating a database with initial data when the application starts. Used for default admin accounts, reference data, or sample content.

```csharp
static async Task SeedAdminUserAsync(IServiceProvider serviceProvider)
{
    // Get required services from dependency injection container
    var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
    var configuration = serviceProvider.GetRequiredService<IConfiguration>();

    // Create Admin role if it doesn't exist
    const string adminRole = "Admin";
    if (!await roleManager.RoleExistsAsync(adminRole))  // <-- Check if role exists in DB
    {
        await roleManager.CreateAsync(new IdentityRole(adminRole));  // <-- Create the role
    }

    // Read admin credentials from configuration (NOT hardcoded!)
    string? adminEmail = configuration["AdminCredentials:Email"];      // <-- From appsettings or env var
    string? adminPassword = configuration["AdminCredentials:Password"];
    
    // ... user creation logic
}
```

**Admin Seeding Flow:**
```
+-----------------------------------------------------------------------+
|                   ADMIN USER SEEDING (on startup)                     |
+-----------------------------------------------------------------------+
|                                                                       |
|   +-----------------+   +---------------------+   +----------------+ |
|   | Configuration   |   |   Seed Function     |   |   Database     | |
|   |                 |   |                     |   |                | |
|   | AdminEmail      |-->| 1. Create "Admin"   |-->| AspNetRoles    | |
|   | AdminPassword   |   |    role if needed   |   | +------------+ | |
|   |                 |   |                     |   | |Id: 1       | | |
|   | (from env var   |   | 2. Create admin     |-->| |Name: Admin | | |
|   |  or secrets)    |   |    user if needed   |   | +------------+ | |
|   +-----------------+   |                     |   |                | |
|                         | 3. Assign role      |-->| AspNetUsers    | |
|                         |    to user          |   | +------------+ | |
|                         |                     |   | |admin@...   | | |
|                         +---------------------+   | +------------+ | |
|                                                   +----------------+ |
|                                                                       |
|   NOTE: Credentials come from environment variables in production!    |
|                                                                       |
+-----------------------------------------------------------------------+
```

#### 7. Security Headers Middleware

> **DEFINITION: Middleware**  
> Code that runs for every HTTP request/response, forming a pipeline. Each middleware can process the request, pass it to the next middleware, and then process the response. Think of it like security checkpoints at an airport.

```csharp
app.Use(async (context, next) =>   // <-- Custom middleware (runs for every request)
{
    // Each header protects against specific attacks:
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";  // <-- Prevent MIME type sniffing
    context.Response.Headers["X-Frame-Options"] = "DENY";            // <-- Prevent clickjacking
    context.Response.Headers["X-XSS-Protection"] = "1; mode=block";  // <-- Enable XSS filter
    context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";  // <-- Limit referrer info
    context.Response.Headers["Permissions-Policy"] = "accelerometer=(), camera=(), ...";  // <-- Disable device APIs
    await next();  // <-- Call the next middleware in the pipeline
});
```

**Middleware Pipeline:**
```
+-----------------------------------------------------------------------+
|                      HTTP REQUEST PIPELINE                            |
+-----------------------------------------------------------------------+
|                                                                       |
|   Incoming Request                                                    |
|         |                                                             |
|         v                                                             |
|   +------------------------+                                          |
|   |  Security Headers      |---- Adds X-Frame-Options, etc.          |
|   +------------------------+                                          |
|              |                                                        |
|   +------------------------+                                          |
|   |  UseHttpsRedirect      |---- Redirects HTTP -> HTTPS             |
|   +------------------------+                                          |
|              |                                                        |
|   +------------------------+                                          |
|   |  UseAuthentication     |---- Checks auth cookies, populates User |
|   +------------------------+                                          |
|              |                                                        |
|   +------------------------+                                          |
|   |  UseAuthorization      |---- Checks if user can access resource  |
|   +------------------------+                                          |
|              |                                                        |
|   +------------------------+                                          |
|   |  Razor Pages           |---- Executes your page code             |
|   +------------------------+                                          |
|              |                                                        |
|   Outgoing Response (with security headers added)                     |
|                                                                       |
+-----------------------------------------------------------------------+
```

#### 8. Health Checks

> **DEFINITION: Health Check**  
> An endpoint that reports whether your application is running correctly. Used by Docker, Kubernetes, and load balancers to detect unhealthy instances and restart or remove them.

```csharp
builder.Services.AddHealthChecks()
    .AddDbContextCheck<ApplicationDbContext>("database");  // <-- Verifies DB connection works

app.MapHealthChecks("/health");  // <-- Exposes health check at this URL
```

---

### Dependency Injection & Services

> **DEFINITION: Dependency Injection (DI)**  
> A design pattern where objects receive their dependencies from an external source rather than creating them internally. Instead of `new BlogService()`, the framework provides it. Benefits: easier testing, loose coupling, centralized configuration.

> **DEFINITION: Service Lifetime**  
> How long a service instance lives:
> - **Singleton**: One instance for the entire application lifetime
> - **Scoped**: One instance per HTTP request (most common for database work)
> - **Transient**: New instance every time it's requested

All services are registered in `Program.cs`:

| Service | Lifetime | Purpose |
|---------|----------|---------|
| `ApplicationDbContext` | Scoped | Database access |
| `ProjectService` | Scoped | Project CRUD operations |
| `BlogService` | Scoped | Blog CRUD operations |
| `SkillService` | Scoped | Skill CRUD operations |
| `ContactService` | Scoped | Contact message operations |
| `MarkdownService` | Singleton | Markdown to HTML (stateless) |
| `RecaptchaService` | Scoped | reCAPTCHA validation |
| `ILoginCooldownService` | Singleton | In-memory rate limiting |

**How Dependency Injection Works:**
```
+-----------------------------------------------------------------------+
|                   DEPENDENCY INJECTION IN ACTION                      |
+-----------------------------------------------------------------------+
|                                                                       |
|   1. REGISTRATION (Program.cs):                                       |
|   +----------------------------------------------+                   |
|   |  builder.Services.AddScoped<BlogService>();  |                   |
|   +----------------------------------------------+                   |
|                         |                                             |
|                         v                                             |
|   2. DI CONTAINER (knows how to create services):                     |
|   +----------------------------------------------+                   |
|   |  Service Registry:                           |                   |
|   |  * BlogService      -> Scoped                |                   |
|   |  * ProjectService   -> Scoped                |                   |
|   |  * MarkdownService  -> Singleton             |                   |
|   +----------------------------------------------+                   |
|                         |                                             |
|                         v                                             |
|   3. INJECTION (framework creates and provides):                      |
|   +----------------------------------------------+                   |
|   |  public class BlogModel : PageModel          |                   |
|   |  {                                           |                   |
|   |      // Constructor injection                |                   |
|   |      public BlogModel(BlogService blog)      | <-- Framework     |
|   |      {                                       |     provides the  |
|   |          _blogService = blog;                |     BlogService   |
|   |      }                                       |     automatically!|
|   |  }                                           |                   |
|   +----------------------------------------------+                   |
|                                                                       |
+-----------------------------------------------------------------------+
```

---

### Database Layer

#### ApplicationDbContext

The `ApplicationDbContext` inherits from `IdentityDbContext` for ASP.NET Core Identity support:

```csharp
public class ApplicationDbContext : IdentityDbContext  // <-- Inherits Identity tables
{
    // Each DbSet becomes a table in the database
    public DbSet<Project> Projects { get; set; }         // <-- Projects table
    public DbSet<BlogPost> BlogPosts { get; set; }       // <-- BlogPosts table
    public DbSet<Skill> Skills { get; set; }             // <-- Skills table
    public DbSet<ContactMessage> ContactMessages { get; set; }  // <-- ContactMessages table

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);  // <-- IMPORTANT: Configure Identity tables first

        // Unique constraint on blog post slugs (URLs must be unique)
        builder.Entity<BlogPost>()
            .HasIndex(b => b.Slug)
            .IsUnique();

        // Seed data for initial projects, skills, and blog posts
        // ...
    }
}
```

#### Database Tables

| Table | Purpose |
|-------|---------|
| `Projects` | Portfolio projects |
| `BlogPosts` | Blog content |
| `Skills` | Technologies/skills |
| `ContactMessages` | Contact form submissions |
| `AspNetUsers` | Identity users |
| `AspNetRoles` | Identity roles |
| `AspNetUserRoles` | User-role mappings |
| *Other Identity tables* | Claims, tokens, logins |

#### Automatic Migrations

> **DEFINITION: Migration**  
> A migration is a set of changes to your database schema (adding tables, columns, indexes). Instead of manually writing SQL, you describe changes in C# and EF Core generates the SQL.

Migrations are automatically applied on startup.

---

### Authentication & Authorization

#### Authentication Flow

```
1. User visits /Identity/Account/Login
2. reCAPTCHA validation (if configured)
3. Check login cooldown
4. Validate credentials
5. If 2FA enabled -> Redirect to /Identity/Account/LoginWith2fa
6. Issue authentication cookie
7. Redirect to /Admin
```

#### Two-Factor Authentication (2FA)

The application supports TOTP-based 2FA:

1. **Setup**: Admin enables 2FA via `/Identity/Account/Manage/EnableAuthenticator`
2. **QR Code**: Generated server-side using QRCoder library
3. **Validation**: Authenticator app codes verified against stored secret
4. **Recovery Codes**: 10 one-time backup codes generated

---

## Data Models

> **DEFINITION: Model**  
> A C# class that represents the structure of your data. Each property becomes a column in the database table.

> **DEFINITION: Data Annotations**  
> Attributes like `[Required]`, `[StringLength(200)]` that add validation rules and database constraints to properties.

### BlogPost

```csharp
public class BlogPost
{
    public int Id { get; set; }              // <-- Primary key (auto-increment)
    
    [Required]
    [StringLength(200)]
    public string Title { get; set; }
    
    public string Slug { get; set; }          // <-- URL-friendly version: "my-first-post"
    
    [Required]
    [StringLength(500)]
    public string Excerpt { get; set; }       // <-- Short preview text
    
    [Required]
    public string Content { get; set; }       // <-- Full Markdown content
    
    public string Author { get; set; } = "Zayne Dockery";
    public string? ImageUrl { get; set; }
    public DateTime PublishedDate { get; set; }
    public bool IsPublished { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    // COMPUTED PROPERTY (not stored in database)
    public bool IsVisible => IsPublished && PublishedDate <= DateTime.UtcNow;
}
```

**Key Methods:**
- `GenerateSlug(title)` - Converts title to URL-friendly format
- `GetReadingTime()` - Calculates estimated reading time
- `GetFormattedDate()` - Returns human-readable date

### Project

```csharp
public class Project
{
    public int Id { get; set; }
    [Required] [StringLength(200)]
    public string Title { get; set; } = string.Empty;
    [Required] [StringLength(500)]
    public string Description { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public int Year { get; set; }
    public int? EndYear { get; set; }         // <-- null = ongoing project
    public string? Tags { get; set; }         // <-- "C#, Azure, Docker" (comma-separated)
    [Url] public string? GitHubUrl { get; set; }
    [Url] public string? LiveUrl { get; set; }
    public bool IsPublished { get; set; }
    public int DisplayOrder { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool HasLinks => !string.IsNullOrEmpty(GitHubUrl) || !string.IsNullOrEmpty(LiveUrl);
}
```

**Key Methods:**
- `GetTagsList()` - Splits comma-separated tags into a list
- `GetYearDisplay()` - Returns formatted year range

### Skill

```csharp
public class Skill
{
    public int Id { get; set; }
    [Required] [StringLength(100)]
    public string Name { get; set; } = string.Empty;
    public string? IconClass { get; set; }
    public string? CustomIconPath { get; set; }
    public int YearStarted { get; set; }
    [Required]
    public string Category { get; set; } = string.Empty;
    [Range(1, 5)]
    public int ProficiencyLevel { get; set; }
    public int DisplayOrder { get; set; }
    public bool ShowOnHomePage { get; set; }
    public bool ShowOnAboutPage { get; set; }
    public bool IsPublished { get; set; }
    public int YearsOfExperience => DateTime.Now.Year - YearStarted;
}
```

### ContactMessage

```csharp
public class ContactMessage
{
    public int Id { get; set; }
    [Required] [StringLength(100)]
    public string Name { get; set; } = string.Empty;
    [Required] [EmailAddress] [StringLength(200)]
    public string Email { get; set; } = string.Empty;
    [Required] [StringLength(5000)]
    public string Message { get; set; } = string.Empty;
    public DateTime SubmittedAt { get; set; }
    public bool IsRead { get; set; }
    public bool IsImportant { get; set; }
    public bool IsReplied { get; set; }
    public string? IpAddress { get; set; }
    public string? Notes { get; set; }
}
```

---

## Services Layer

> **DEFINITION: Service**  
> A class that encapsulates business logic and data access. Services keep your page code clean by moving complex operations into reusable methods.

### BlogService

| Method | Description |
|--------|-------------|
| `GetPublishedPostsAsync()` | Returns visible posts, newest first |
| `GetRecentPostsAsync(int count)` | Returns N most recent posts |
| `GetPostBySlugAsync(string slug)` | Finds post by URL slug |
| `GetPostByIdAsync(int id)` | Finds post by ID |
| `GetAllPostsAsync()` | Returns all posts (admin) |
| `SearchPostsAsync(string term)` | Full-text search |
| `GetPublishedCountAsync()` | Count of visible posts |
| `CreatePostAsync(BlogPost post)` | Creates new post with unique slug |
| `UpdatePostAsync(BlogPost post)` | Updates existing post |
| `DeletePostAsync(int id)` | Removes post |
| `PublishPostAsync(int id)` | Sets IsPublished = true |
| `UnpublishPostAsync(int id)` | Sets IsPublished = false |
| `EnsureUniqueSlugAsync(string slug)` | Appends numbers for duplicate slugs |

### ProjectService

| Method | Description |
|--------|-------------|
| `GetAllProjectsAsync()` | Returns published projects, sorted by year |
| `GetAllProjectsForAdminAsync()` | Returns all projects (admin) |
| `GetFeaturedProjectsAsync(int count)` | Returns N featured projects |
| `GetProjectByIdAsync(int id)` | Finds project by ID |
| `CreateProjectAsync(Project)` | Creates new project |
| `UpdateProjectAsync(Project)` | Updates existing project |
| `DeleteProjectAsync(int id)` | Removes project |

### SkillService

| Method | Description |
|--------|-------------|
| `GetAllSkillsAsync()` | Returns published skills |
| `GetHomePageSkillsAsync()` | Skills marked for home page |
| `GetAboutPageSkillsAsync()` | Skills marked for about page |
| `GetSkillsByCategoryAsync()` | Groups skills by category |
| `GetSkillByIdAsync(int id)` | Finds skill by ID |
| `GetCategoriesAsync()` | List distinct categories |
| `GetSkillCountAsync()` | Count of published skills |
| `GetAllSkillsForAdminAsync()` | Returns all skills (admin) |
| `CreateSkillAsync(Skill)` | Creates new skill |
| `UpdateSkillAsync(Skill)` | Updates existing skill |
| `DeleteSkillAsync(int id)` | Removes skill |
| `ToggleHomePageVisibilityAsync(int id)` | Toggle home page display |
| `TogglePublishedAsync(int id)` | Toggle published status |

### ContactService

| Method | Description |
|--------|-------------|
| `SubmitMessageAsync(ContactMessage)` | Saves new contact message |
| `GetAllMessagesAsync()` | Returns all messages, newest first |
| `GetUnreadMessagesAsync()` | Returns unread messages only |
| `GetUnreadCountAsync()` | Count of unread messages |
| `MarkAsReadAsync(int id)` | Marks message as read |
| `DeleteMessageAsync(int id)` | Removes message |
| `MarkAsImportantAsync(int id, bool)` | Toggle important flag |
| `GetMessageByIdAsync(int id)` | Finds message by ID |
| `GetImportantMessagesAsync()` | Returns important messages |

### MarkdownService

Uses Markdig library for Markdown processing:

```csharp
public class MarkdownService
{
    private readonly MarkdownPipeline _pipeline;
    
    public MarkdownService()
    {
        _pipeline = new MarkdownPipelineBuilder()
            .UseAdvancedExtensions()
            .UseAutoLinks()
            .UseEmojiAndSmiley()
            .Build();
    }

    public string ConvertToHtml(string? markdown)
    {
        if (string.IsNullOrWhiteSpace(markdown))
            return string.Empty;
        return Markdown.ToHtml(markdown, _pipeline);
    }
}
```

### RecaptchaService

Validates Google reCAPTCHA v3 tokens:

**reCAPTCHA Flow (External API):**
```
+-----------------------------------------------------------------------+
|                   reCAPTCHA v3 VERIFICATION FLOW                      |
+-----------------------------------------------------------------------+
|                                                                       |
|   +----------+                         +---------------------------+  |
|   | User's   |  1. Page loads          |      GOOGLE SERVERS       |  |
|   | Browser  |------------------------>| recaptcha/api.js          |  |
|   |          |                         |                           |  |
|   |          |  2. User interacts      | - Analyzes mouse moves    |  |
|   |          |  (invisible scoring)    | - Tracks timing patterns  |  |
|   |          |                         |                           |  |
|   |          |  3. Form submitted      |                           |  |
|   +----------+                         +---------------------------+  |
|        |                                            |                 |
|        v                                            |                 |
|   +---------------------------+    POST /siteverify |                 |
|   |    YOUR SERVER            |   { secret, token } |                 |
|   |                           |-------------------->|                 |
|   |  RecaptchaService         |                     |                 |
|   |   .ValidateAsync()        |<--------------------|                 |
|   |                           |  { success: true,   |                 |
|   |  if (score >= 0.5)        |    score: 0.9 }     |                 |
|   |    -> Allow login         |                     |                 |
|   +---------------------------+                     |                 |
|                                                                       |
+-----------------------------------------------------------------------+
```

### LoginCooldownService

Implements progressive rate limiting for login attempts:

```
+-----------------------------------------------------------------------+
|               PROGRESSIVE COOLDOWN (vs Account Lockout)               |
+-----------------------------------------------------------------------+
|                                                                       |
|   TRADITIONAL LOCKOUT              THIS APP'S APPROACH                |
|   (problematic):                   (progressive delays):              |
|   +------------------------+      +-----------------------------+     |
|   | 5 failures -> LOCKED   |      | Attempt 1-2: Instant        |     |
|   |                        |      | Attempt 3:   Wait 30s       |     |
|   | X Attacker can lock    |      | Attempt 4:   Wait 1m        |     |
|   |   out legitimate       |      | Attempt 5+:  Wait 5m        |     |
|   |   users!               |      |                             |     |
|   |                        |      | + Slows attackers           |     |
|   | X Denial of Service    |      | + Never locks out           |     |
|   +------------------------+      | + Clears on success         |     |
|                                   +-----------------------------+     |
|                                                                       |
+-----------------------------------------------------------------------+
```

| Method | Description |
|--------|-------------|
| `RecordFailedAttemptAsync(string id)` | Increment failure count |
| `RecordSuccessAsync(string id)` | Clear failures on successful login |
| `GetRemainingCooldownAsync(string id)` | Time until next attempt allowed |
| `IsAttemptAllowedAsync(string id)` | Check if login is currently allowed |
| `GetFailedAttemptCountAsync(string id)` | Get number of failures |

---

## Pages & Views

> **DEFINITION: Razor Page**  
> A pair of files that work together:
> - `.cshtml` -- The **view** (HTML with embedded C# using `@` syntax)
> - `.cshtml.cs` -- The **page model** (C# class with handlers like `OnGet()`, `OnPost()`)

### Public Pages

#### Home Page (`/Index`)

Loads featured projects, recent blog posts, and skills for homepage display.

**Sections:**
1. Hero section with ASCII logo and introduction
2. Skills carousel (auto-scrolling)
3. Projects horizontal scroll gallery
4. Recent blog posts
5. Contact CTA

#### About Page (`/About`)

Loads skills and dynamically scans the `wwwroot/images/tools-languages/` directory for tool icons.

#### Blog Page (`/Blog`)

Lists all published blog posts sorted by date.

#### Blog Post Page (`/BlogPost`)

Loads a blog post by slug, converts Markdown content to HTML using MarkdownService.

URL pattern: `/BlogPost/getting-started-with-razor-pages`

#### Contact Page (`/Contact`)

Handles contact form submissions with validation and reCAPTCHA.

#### Error Page (`/Error`)

Handles unhandled exceptions with request ID for debugging.

---

### Admin Pages

All admin pages require the "Admin" role via folder-level authorization.

#### Admin Dashboard (`/Admin/Index`)

Displays overview statistics:
- Total/Published/Draft blog posts
- Total projects
- Unread contact messages

#### Blog Management (`/Admin/Blog/*`)

| Page | Purpose |
|------|---------|
| `Index` | List all posts with publish toggle |
| `Create` | New post form |
| `Edit` | Edit existing post |
| `Delete` | Delete confirmation |

#### Project Management (`/Admin/Projects/*`)

CRUD operations for portfolio projects.

#### Skill Management (`/Admin/Skills/*`)

CRUD operations for skills/technologies.

#### Mail Management (`/Admin/Mail/Index`)

Contact message inbox with filtering (All, Unread, Important, Read).

---

### Identity Pages (Authentication)

#### Login (`/Identity/Account/Login`)

**Features:**
1. reCAPTCHA v3 validation (bot protection)
2. Progressive cooldown after failed attempts
3. Redirect to 2FA if enabled
4. Security event logging

**Complete Login Flow:**
```
+-----------------------------------------------------------------------+
|                     LOGIN AUTHENTICATION FLOW                         |
+-----------------------------------------------------------------------+
|                                                                       |
|   +---------+                                                         |
|   | Browser |--- POST /Identity/Account/Login -----------------+      |
|   |         |    { email, password, recaptcha_token }           |      |
|   +---------+                                                  |      |
|                                                                |      |
|   +----------------------------------------------------------------+  |
|   |                       YOUR SERVER                              |  |
|   |                                                                |  |
|   |  STEP 1: Check Cooldown (LoginCooldownService)                 |  |
|   |    -> If in cooldown, block immediately                        |  |
|   |                                                                |  |
|   |  STEP 2: Verify reCAPTCHA (RecaptchaService -> Google)         |  |
|   |    -> If score < 0.5, block (likely bot)                       |  |
|   |                                                                |  |
|   |  STEP 3: Validate Credentials (SignInManager -> SQL Server)    |  |
|   |    -> SUCCESS:    Clear cooldown, issue cookie, -> /Admin      |  |
|   |    -> NEEDS 2FA:  Redirect to LoginWith2fa                     |  |
|   |    -> FAILED:     Record failure, increase cooldown            |  |
|   |                                                                |  |
|   +----------------------------------------------------------------+  |
|                                                                       |
+-----------------------------------------------------------------------+
```

#### Two-Factor Authentication (`/Identity/Account/LoginWith2fa`)

Handles TOTP code verification after password login.

#### Enable Authenticator (`/Identity/Account/Manage/EnableAuthenticator`)

Generates QR code for authenticator app setup using QRCoder library.

#### Change Password (`/Identity/Account/Manage/ChangePassword`)

Standard password change with current password verification.

---

## Database Configuration (Azure SQL)

### Connection String Formats

**Local Development (LocalDB):**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=aspnet-WebApp_Portfolio;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

**Docker (SQL Server Container):**
```
Server=db;Database=Portfolio;User Id=sa;Password=YourPassword;TrustServerCertificate=True;
```

**Azure SQL:**
```
Server=tcp:yourserver.database.windows.net,1433;Database=Portfolio;User ID=admin;Password=YourPassword;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;
```

### Migrations

Migrations are stored in `Data/Migrations/`:

| Migration | Purpose |
|-----------|---------|
| `00000000000000_CreateIdentitySchema` | ASP.NET Core Identity tables |
| `20260113200836_AddPortfolioModels` | Projects, BlogPosts, Skills, ContactMessages |
| `20260113205707_FixSeedDataDates` | Fix UTC date issues in seed data |
| `20260113235014_AddIsImportantToContactMessage` | Add important flag to messages |

### Seed Data

The `ApplicationDbContext.OnModelCreating()` method seeds initial data:
- 2 sample projects
- 8 skills (C#, Python, Java, SQL, etc.)
- 3 sample blog posts

---

## Docker & Deployment

### Dockerfile

Multi-stage build for optimized images:

```
+-----------------------------------------------------------------------+
|                     DOCKER MULTI-STAGE BUILD                          |
+-----------------------------------------------------------------------+
|                                                                       |
|   Stage 1: BUILD                  Stage 2: PUBLISH                    |
|   +------------------------+     +------------------------+          |
|   | SDK Image (~800MB)     |     | From build stage       |          |
|   | * .NET Compiler        |     | dotnet publish          |          |
|   | * NuGet CLI            |---->| -c Release             |          |
|   | * Build tools          |     | Optimizes + copies     |          |
|   | * Your source code     |     | only needed files      |          |
|   +------------------------+     +------------------------+          |
|                                             |                         |
|                                             v                         |
|                                  Stage 3: FINAL                       |
|                                  +------------------------+          |
|                                  | Runtime Image (~200MB) |          |
|                                  | * ASP.NET runtime      |          |
|                                  | * Your DLLs            |          |
|                                  | * Static files         |          |
|                                  | NO compiler            |          |
|                                  | NO source code         |          |
|                                  +------------------------+          |
|                                                                       |
+-----------------------------------------------------------------------+
```

**Key Security Features:**
- Non-root user (`app`)
- Multi-stage build (smaller image, no SDK)
- Health check endpoint
- Non-privileged port (8080)

### Docker Compose

Orchestrates the web app and SQL Server:

```
+-----------------------------------------------------------------------+
|                     DOCKER COMPOSE SETUP                              |
+-----------------------------------------------------------------------+
|                                                                       |
|   +------------- Docker Network --------------------------------+    |
|   |                                                              |    |
|   |   +------------------------+   +-------------------------+  |    |
|   |   |   webapp container     |   |    db container          |  |    |
|   |   | ASP.NET Core App       |   | SQL Server 2022          |  |    |
|   |   | Port: 8080             |==>| Port: 1433 (internal)    |  |    |
|   |   +------------------------+   +-------------------------+  |    |
|   |                                                              |    |
|   +--------------------------------------------------------------+    |
|                                                                       |
|   Volumes: sqldata (DB persistence), portfolio-logs (app logs)        |
|                                                                       |
|   HOST: http://localhost:8080  ====> webapp:8080                      |
|                                                                       |
+-----------------------------------------------------------------------+
```

### Environment Variables

| Variable | Purpose |
|----------|---------|
| `DB_CONNECTION_STRING` | Full database connection string |
| `DB_SA_PASSWORD` | SQL Server SA password |
| `ADMIN_EMAIL` | Admin account email |
| `ADMIN_PASSWORD` | Admin account password |
| `Recaptcha__SiteKey` | reCAPTCHA site key |
| `Recaptcha__SecretKey` | reCAPTCHA secret key |

---

## Security Features

### 1. Security Headers

| Header | Value | Purpose |
|--------|-------|---------|
| `X-Content-Type-Options` | `nosniff` | Prevent MIME sniffing |
| `X-Frame-Options` | `DENY` | Prevent clickjacking |
| `X-XSS-Protection` | `1; mode=block` | Enable browser's XSS filter |
| `Referrer-Policy` | `strict-origin-when-cross-origin` | Limit referrer info |
| `Permissions-Policy` | Restricted | Disable camera, microphone, geolocation |

### 2. Anti-Forgery Tokens

Automatically included in all forms via Razor Pages conventions. Prevents CSRF attacks.

### 3. Progressive Rate Limiting

Instead of account lockout (which enables DoS attacks):
- 1-2 failures: No delay
- 3 failures: 30 seconds
- 4 failures: 1 minute
- 5+ failures: 5 minutes (max)

### 4. Input Validation

Data annotations on all models with server-side validation.

### 5. SQL Injection Prevention

Entity Framework Core with parameterized queries.

### 6. reCAPTCHA v3

Bot protection on login form with configurable score threshold.

### 7. Two-Factor Authentication

TOTP-based 2FA with recovery codes.

### 8. Non-Root Container

Docker runs as `app` user (UID 1654).

---

## Configuration Files

### appsettings.json

Base configuration (committed to Git): connection strings, Serilog settings, reCAPTCHA config.

### appsettings.Development.json

Development-only overrides: detailed errors, debug logging.

### appsettings.Secrets.json (gitignored)

Local secrets: admin credentials, API keys.

**Configuration Priority (highest to lowest):**
1. Environment Variables
2. appsettings.Secrets.json
3. appsettings.{Environment}.json
4. appsettings.json
5. Hardcoded defaults in code

---

## Frontend Architecture

### Layout System

**_Layout.cshtml** provides:
- HTML document structure
- Open Graph meta tags
- CSS/JS includes
- Animated squares background canvas
- Parallax glow effects
- Sidebar navigation
- Main content area

### Sidebar Navigation

**_Sidebar.cshtml** contains:
- Logo with link to home
- ASCII logo toggle
- Navigation menu with active state highlighting
- Admin link (for authenticated admins only)
- Login/logout links

### JavaScript Files

| File | Purpose |
|------|---------|
| `site.js` | Main site functionality (navigation, interactions) |
| `squares-background.js` | Animated grid background using HTML5 Canvas |

### CSS Architecture

Single `site.css` file with:
- CSS variables for theming
- Responsive design
- Component styles
- Animation definitions

---

## Complete Function Reference

### Model Helper Functions

| Model | Function | Returns | Example |
|-------|----------|---------|---------|
| `BlogPost` | `GenerateSlug(title)` | URL-friendly slug | `"Hello World!"` -> `"hello-world"` |
| `BlogPost` | `GetFormattedDate()` | Readable date | `"January 15, 2025"` |
| `BlogPost` | `GetReadingTime()` | Read estimate | `"5 min read"` |
| `Project` | `GetTagsList()` | List of strings | `"C#, Azure"` -> `["C#", "Azure"]` |
| `Project` | `GetYearDisplay()` | Year range | `"2024 - Present"` |
| `Skill` | `GetFullIconClass()` | Bootstrap class | `"bi bi-code-slash"` |
| `Skill` | `GetProficiencyText()` | Level name | `"Intermediate"` |
| `ContactMessage` | `GetFormattedDate()` | Full date/time | `"Jan 15, 2025 at 3:30 PM"` |
| `ContactMessage` | `GetRelativeTime()` | Relative time | `"5 minutes ago"` |
| `ContactMessage` | `GetPreview(100)` | Truncated text | `"Hello, I wanted to..."` |

### Service Methods Summary

**BlogService**: 14 methods for blog CRUD and queries  
**ProjectService**: 6 methods for project CRUD  
**SkillService**: 15 methods for skill CRUD and queries  
**ContactService**: 9 methods for message management  
**MarkdownService**: 1 method for HTML conversion  
**RecaptchaService**: 1 method for validation  
**LoginCooldownService**: 5 methods for rate limiting

---

## Quick Start Commands

```bash
# LOCAL DEVELOPMENT
dotnet run --project WebApp_Portfolio
dotnet watch run --project WebApp_Portfolio

# DATABASE MIGRATIONS
dotnet ef database update --project WebApp_Portfolio
dotnet ef migrations add MigrationName --project WebApp_Portfolio

# DOCKER
docker build -t portfolio -f WebApp_Portfolio/Dockerfile .
docker run -p 8080:8080 portfolio

# DOCKER COMPOSE
docker-compose up -d
docker-compose logs -f webapp
docker-compose down
docker-compose down -v          # WARNING: Deletes database!
docker-compose up -d --build
```

---

*This documentation covers the complete architecture of the WebApp_Portfolio application, excluding SIEM integration as requested.*
