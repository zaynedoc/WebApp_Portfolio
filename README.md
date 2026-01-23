# Portfolio Web Application

My modern, personal portfolio website built with ASP.NET Core Razor Pages and Entity Framework Core, showcasing my projects, blog posts, and professional skills.

![.NET](https://img.shields.io/badge/.NET-10-512BD4?style=flat-square&logo=dotnet)
![C#](https://img.shields.io/badge/C%23-14.0-239120?style=flat-square&logo=csharp)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-Razor%20Pages-512BD4?style=flat-square&logo=dotnet)
![Entity Framework](https://img.shields.io/badge/Entity%20Framework-10.0-512BD4?style=flat-square&logo=dotnet)
![SQL Server](https://img.shields.io/badge/SQL%20Server-Database-CC2927?style=flat-square&logo=microsoftsqlserver)
![Three.js](https://img.shields.io/badge/Three.js-r128-000000?style=flat-square&logo=threedotjs)
![Bootstrap](https://img.shields.io/badge/Bootstrap-Icons-7952B3?style=flat-square&logo=bootstrap)
![Markdig](https://img.shields.io/badge/Markdig-0.44.0-00ADD8?style=flat-square&logo=markdown)

Live Site: [zaynedoc.dev](https://zaynedoc.dev)

---

## Technologies & Frameworks

### Backend
- .NET 10
- C# 14.0
- ASP.NET Core Razor Pages
- Entity Framework Core 10.0
- SQL Server
- ASP.NET Core Identity

### Frontend
- HTML5 / CSS3
- JavaScript (ES6+)
- Three.js (r128)
- Bootstrap Icons
- Responsive Design

### Key NuGet Packages
- `Microsoft.AspNetCore.Identity.EntityFrameworkCore` (10.0.1)
- `Microsoft.EntityFrameworkCore.SqlServer` (10.0.1)
- `Markdig` (0.44.0) - Markdown to HTML conversion
- `Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore` (10.0.1)

---

## Features

### Public-Facing
- /Home - Hero section with animated 3D ASCII text effect component
- /About - Personal bio and skills summary
- /Projects - Horizontal scrolling gallery of featured projects
- /Blog - Markdown-based blog with syntax highlighting
- /Contact - Contact form for visitor messages

### Admin Panel
Secure admin area with role-based access control:
- Project Management - CRUD operations for portfolio projects
- Blog Management - Create, edit, and publish blog posts with Markdown support
- Skills Management - Manage technology skills with custom/Bootstrap icons
- Mail Management - View and manage contact form submissions
- Draft Support - Save blog posts as drafts before publishing
- SQL Server Database - Robust data storage and retrieval from admin panel

### Technical Features
- Authentication & Authorization - ASP.NET Core Identity with role-based access
- Database Migrations - Entity Framework Core migrations
- Markdown Support - Write blog posts in Markdown with Markdig
- SEO Optimization - Open Graph and Twitter Card meta tags
- Custom Services - Service layer pattern for business logic
  - `ProjectService` - Project data management
  - `BlogService` - Blog post operations
  - `SkillService` - Skills data management
  - `ContactService` - Contact message handling
  - `MarkdownService` - Markdown to HTML conversion

---

## Project Structure

```
WebApp_Portfolio/
├── Areas/
│   └── Identity/              # ASP.NET Identity UI customization
│       └── Pages/
│           └── Account/       # Login/Register pages
├── Data/
│   ├── ApplicationDbContext.cs        # EF Core DbContext
│   └── Migrations/                    # Database migrations
├── Models/
│   ├── BlogPost.cs                    # Blog post entity
│   ├── Project.cs                     # Project entity
│   ├── Skill.cs                       # Skill entity
│   └── ContactMessage.cs              # Contact form entity
├── Pages/
│   ├── Admin/                         # Admin panel pages
│   │   ├── Blog/                      # Blog CRUD
│   │   ├── Projects/                  # Project CRUD
│   │   ├── Skills/                    # Skills CRUD
│   │   └── Mail/                      # Contact messages
│   ├── Shared/
│   │   ├── _Layout.cshtml             # Main layout
│   │   ├── _AdminLayout.cshtml        # Admin layout
│   │   └── _Sidebar.cshtml            # Admin sidebar
│   ├── Index.cshtml                   # Home page
│   ├── About.cshtml                   # About page
│   ├── Contact.cshtml                 # Contact form
│   ├── Projects.cshtml                # Projects listing
│   ├── Blog.cshtml                    # Blog listing
│   └── BlogPost.cshtml                # Individual blog post
├── Services/
│   ├── ProjectService.cs              # Project business logic
│   ├── BlogService.cs                 # Blog business logic
│   ├── SkillService.cs                # Skills business logic
│   ├── ContactService.cs              # Contact form logic
│   └── MarkdownService.cs             # Markdown processing
├── wwwroot/
│   ├── css/
│   │   └── site.css                   # Custom styles
│   ├── js/
│   │   ├── site.js                    # General JavaScript
│   │   ├── ascii-text.js              # Three.js ASCII effect
│   │   └── tilted-card.js             # Card animations
│   └── images/                        # Static images
├── Program.cs                         # Application entry point
└── appsettings.json                   # Configuration
```

---

## Setup & Installation

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [SQL Server](https://www.microsoft.com/sql-server) or [SQL Server Express](https://www.microsoft.com/sql-server/sql-server-downloads)
- [Visual Studio 2025](https://visualstudio.microsoft.com/) or [Visual Studio Code](https://code.visualstudio.com/)

### Installation Steps

1. Clone the repository
   ```bash
   git clone https://github.com/zaynedoc/WebApp_Portfolio.git
   cd WebApp_Portfolio
   ```

2. Update the connection string
   
   Create `appsettings.Secrets.json` in the project root (or modify `appsettings.json`):
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=PortfolioDB;Trusted_Connection=True;MultipleActiveResultSets=true"
     }
   }
   ```

3. Apply database migrations
   ```bash
   cd WebApp_Portfolio
   dotnet ef database update
   ```

4. Run the application
   ```bash
   dotnet run
   ```

5. Access the site
   - Navigate to `https://localhost:5001` or `http://localhost:5000`

### Creating an Admin Account

To access the admin panel (`/Admin`), you need to:

1. Register a new account through the site
2. Manually promote the user to Admin role in the database:
   ```sql
   -- Add Admin role
   INSERT INTO AspNetRoles (Id, Name, NormalizedName) 
   VALUES (NEWID(), 'Admin', 'ADMIN');
   
   -- Assign user to Admin role
   INSERT INTO AspNetUserRoles (UserId, RoleId)
   VALUES ('your-user-id', 'admin-role-id');
   ```

---

## Development

### Building the Project
```bash
dotnet build
```

### Creating New Migrations
```bash
dotnet ef migrations add MigrationName
dotnet ef database update
```

### Running in Development
```bash
dotnet run --environment Development
```

---

## Acknowledgments

Components were utilized from the following open-source projects:

- Three.js - 3D graphics library
- Markdig - Markdown processing
- Bootstrap Icons - Icon library
- ASP.NET Core Team - Framework and tools