# 🚀 Project Name - CourtSide



CourtSide is a tennis management and scoring web application designed to track real-time match results, player rankings, tournament schedules, and venue details across professional tours.



![.NET Version](https://img.shields.io/badge/.NET-10.0-purple) 

![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-10.0-blue)

![License](https://img.shields.io/badge/license-MIT-green)



---



## 📋 Table of Contents



- [About the Project](#about-the-project)

- [Prerequisites](#prerequisites)

- [Getting Started](#getting-started)

- [Project Structure](#project-structure)

- [Technologies Used](#technologies-used)

- [Features](#features)

- [Usage](#usage)

- [Database Setup](#database-setup)

- [Configuration](#configuration)

- [Contributing](#contributing)

- [License](#license)

- [Contact](#contact)





## About the Project



- An **ASP.NET Core MVC** web application built for tennis fans to track match scores, players, rankings, and upcoming tournaments and events. Built with **Entity Framework Core**   - and **SQL Server**, the platform includes role-based administration tools that allow administrators to dynamically create, edit, and delete records.



- [Technologies Used]

- Backend: C#, .NET 10.0, ASP.NET Core MVC, Entity Framework Core

- Database: Microsoft SQL Server

- Frontend: Bootstrap 5, Bootstrap Icons, Inter & Montserrat Google Fonts, JavaScript / jQuery



---



## Prerequisites

- [.NET SDK 10.0+](https://dotnet.microsoft.com/download)

- [Visual Studio 2022 or 2026](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/)

- [SQL Server](https://www.microsoft.com/en-us/sql-server) or SQLite (if used)

- [Git](https://git-scm.com/)



---



## Getting Started



- Clone the repository:

  - Open Terminal (Developer PowerShell / Terminal) in Visual Studio. **View -> Terminal**

  - Navigate to the folder where you want the project saved (for example, `cd C:\Projects`) and enter the command:



  ```bash

  cd C:\Projects

  ```



- Then run:



  ```bash

  git clone [https://github.com/YordanSoftDev/CourtSide.Web.App-Project.git](https://github.com/YordanSoftDev/CourtSide.Web.App-Project.git)

  ```



- Configure the application:

  - The application uses local configuration settings stored in `appsettings.json`.      

  - Configure your database connection string in `appsettings.json` 



- Set up and run the project:

  - In Package Manager Console:

  - Run Entity Framework migrations to set up the database: 



  ```powershell

  Update-Database 

  ```

- Run the project: 

  ```bash

  dotnet run

  ```



---



## Project Structure



  CourtSide.Web.App-Project/

  --CourtSide.Common/         Validation constants and matches enumerations

  --CourtSide.Data/           DbContext, migrations, and database configuration

  --CourtSide.Data.Common     Shared base contracts, interfaces, and constants

  --CourtSide.Data.Models/    Domain entities and database models

  --CourtSide.Infrastructure  Filters and middlewares

  --CourtSide.Services.Core/  Core business logic and service implementations

  --CourtSide.Services.Tests  Tests for all services

  --CourtSide.ViewModels/     Input/Output View Models for UI interaction

  --CourtSide.Web/            ASP.NET Core MVC Controllers, Views





---



## 🛠️ Technologies Used



| Technology            | Version  | Purpose                          |

|-----------------------|----------|----------------------------------|

| ASP.NET Core MVC      | 10.0     | Web framework                    |

| Entity Framework Core | 10.0     | ORM / Database access            |

| SQL Server / SQLite   | 10.0     | Database (via EF Core SqlServer) |

| Bootstrap             | 5.3      | Frontend styling                 |

| AutoMapper            | 16.2     | Object-to-object mapping                 |

| Razor Pages / Views   | 10.0     | Server-side HTML rendering       |



---



## ✨ Features



- [ ] User registration and login (ASP.NET Identity) with role-based access

- [ ] CRUD operations for matches, tournaments, players, and rankings

- [ ] Real-time match scoring, schedules, and venue tracking without pagination

- [ ] Server-side and client-side input validation

- [ ] Responsive UI built with Bootstrap 5





---



## 💻 Usage



```

1. Navigate to '/Register' to create an account (password requriments are defined in appsettings.json). For admin account check 'secrets.json'.

2. Log in at '/Login'.

3. Use the dashboard to manage matches, tournaments, players, and rankings.

```



---



## 🗄️ Database Setup



The project uses **Entity Framework Core** with a Code-First approach.



Connection string is configured in `secrets.json`.



```json

"ConnectionStrings": {

    "SqlServerConnection": "Server=localhost;Database=CourtSideWebAppDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"}

```



To create and seed the database:



- In Package Manager Console enter the following two commands:



  ```bash

  dotnet ef migrations add InitialCreate

  dotnet ef database update

  ```



---



## ⚙️ Configuration



Key settings in `secrets.json` (or `appsettings.json`):



```json

{

  "ConnectionStrings": {

    "SqlServerConnection": "Server=localhost\\SQLEXPRESS;Database=CourtSideWebAppDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"

  },

  "Logging": {

    "LogLevel": {

      "Default": "Information"

    }

  }

}

```



> ⚠️ **Never commit sensitive data** (passwords, API keys) to source control. Use `appsettings.Development.json` or environment variables for local secrets.



---



## 🤝 Contributing



Contributions are welcome! To contribute:



1. Fork the repository

2. Create a new branch: `git checkout -b feature/your-feature-name`

3. Commit your changes: `git commit -m "Add some feature"`

4. Push to the branch: `git push origin feature/your-feature-name`

5. Open a Pull Request



---



## 📄 License



This project is licensed under the **MIT License**. See the [LICENSE](LICENSE) file for details.



---



## 📬 Contact



**Yordan Georgiev** – [@YordanSoftDev](https://github.com/YordanSoftDev)



Project Link: [https://github.com/YordanSoftDev/CourtSide.Web.App-Project](https://github.com/YordanSoftDev/CourtSide.Web.App-Project)

---            



*Built as part of the **ASP.NET Fundamentals** course.*
