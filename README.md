# Portfolio Website

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)
![Azure](https://img.shields.io/badge/Azure-App%20Service-0078D4?logo=microsoftazure)
![SQL Server](https://img.shields.io/badge/SQL%20Server-Azure-CC2927?logo=microsoftsqlserver)
![Three.js](https://img.shields.io/badge/Three.js-3D%20Effects-000000?logo=threedotjs)
![License](https://img.shields.io/badge/License-MIT-green)

> Modern portfolio website with 3D animations, blog system, and admin panel. Integrated with ZED-SIEM for security monitoring.

**🌐 Live:** [zaynedoc.dev](https://zaynedoc.dev)

## 🏗️ Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                     zaynedoc.dev                            │
├─────────────────────────────────────────────────────────────┤
│  Pages: Home │ About │ Projects │ Blog │ Contact │ Admin   │
├─────────────────────────────────────────────────────────────┤
│  ASP.NET Core 10 │ Razor Pages │ EF Core │ Identity        │
├─────────────────────────────────────────────────────────────┤
│                    Azure SQL Database                       │
└─────────────────────────────────────────────────────────────┘
                              │
                              ▼ Security Logs
                    ┌──────────────────┐
                    │     ZED-SIEM     │
                    └──────────────────┘
```

## 🛠️ Tech Stack

| Layer | Technology |
|-------|------------|
| **Frontend** | Razor Pages, Three.js, Bootstrap 5 |
| **Backend** | ASP.NET Core 10, C# 14 |
| **Database** | Azure SQL Server (EF Core) |
| **Auth** | ASP.NET Core Identity |
| **Hosting** | Azure App Service |
| **Monitoring** | ZED-SIEM Integration |

## ✨ Features

| Public | Admin Panel |
|--------|-------------|
| 🏠 3D ASCII Hero Animation | 📝 Project CRUD |
| 👤 About & Skills | ✍️ Blog with Markdown |
| 💼 Projects Gallery | 🎯 Skills Management |
| 📰 Markdown Blog | 📬 Contact Messages |
| 📧 Contact Form | 🔐 Role-based Access |

## 🚀 Quick Start

```bash
# Clone
git clone https://github.com/zaynedoc/WebApp_Portfolio.git
cd WebApp_Portfolio/WebApp_Portfolio

# Configure database in appsettings.json

# Run migrations
dotnet ef database update

# Start
dotnet run
# → https://localhost:5001
```

## 📁 Structure

```
WebApp_Portfolio/
├── Pages/
│   ├── Index.cshtml        # Home (3D hero)
│   ├── Projects.cshtml     # Project gallery
│   ├── Blog.cshtml         # Blog listing
│   └── Admin/              # Admin panel
├── Services/               # Business logic
├── Models/                 # EF Core entities
├── Data/                   # DbContext
└── wwwroot/js/
    └── ascii-text.js       # Three.js effects
```

## 🔗 Related

- [ZED-SIEM](https://github.com/zaynedoc/WebApp_ZED) — Security monitoring dashboard
