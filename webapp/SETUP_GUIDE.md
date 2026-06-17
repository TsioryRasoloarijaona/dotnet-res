# Portfolio Web Application - Setup Guide

## Prerequisites
- .NET 8.0 SDK or later
- PostgreSQL 12+
- Visual Studio Code or Rider IDE (optional)

## Database Setup

### Step 1: Create PostgreSQL Database
Connect to PostgreSQL as the postgres user and run the initialization script:

```bash
psql -U postgres -f database/init.sql
```

Or manually connect and execute:
```bash
psql -U postgres -h localhost
```

Then paste the contents of `database/init.sql`

**Credentials used:**
- Username: `postgres`
- Password: `postgres`
- Host: `localhost:5432`
- Database: `portfolio`
- Connection String: `Host=localhost;Port=5432;Database=portfolio;Username=postgres;Password=postgres;`

### Step 2: Verify Database Creation
```bash
psql -U postgres -d portfolio -c "\dt"
```

You should see three tables:
- Addresses
- Owners  
- PortfolioItems

## Application Setup

### Step 1: Install Dependencies
```bash
cd webapp
dotnet restore
```

### Step 2: Build the Project
```bash
dotnet build
```

### Step 3: Run the Application
```bash
dotnet run
```

The application will start on:
- HTTP: `http://localhost:5119`
- HTTPS: `https://localhost:7268`

## Features Implemented

✅ **Dynamic Portfolio Display** - Owner name and profile fetched from PostgreSQL database
✅ **Generic Repository Pattern** - Reusable data access layer
✅ **Dependency Injection** - DbContext and Repository properly injected
✅ **Database Integration** - Full PostgreSQL support with Npgsql driver
✅ **MVC Architecture** - Clean separation of concerns

## Project Structure

```
webapp/
├── Controllers/
│   └── HomeController.cs        # Main controller with Index and Privacy actions
├── Models/
│   ├── BaseEntity.cs            # Base model with ID property
│   ├── Owner.cs                 # Portfolio owner model
│   ├── PortfolioItem.cs         # Portfolio project model
│   ├── Address.cs               # Address model
│   ├── DataEntities.cs          # Entity Framework DbContext
│   └── ErrorViewModel.cs        # Error handling model
├── Interface/
│   └── IGenericRepository.cs    # Generic repository interface
├── Repository/
│   └── GenericRepository.cs     # Generic repository implementation
├── Views/
│   ├── Home/
│   │   ├── Index.cshtml         # Dynamic portfolio homepage
│   │   └── Privacy.cshtml
│   └── Shared/
│       └── _Layout.cshtml       # Master layout
├── wwwroot/                     # Static files (CSS, JS, images)
├── Program.cs                   # Application startup configuration
└── appsettings.json             # Configuration (connection strings, logging)
```

## Customization

### Update Owner Information
Update the owner data in the `Owners` table:

```sql
UPDATE "Owners" 
SET "FullName" = 'Your Name', 
    "Profil" = 'Your Profile Text',
    "Avatar" = 'path/to/your/avatar.jpg'
WHERE "Id" = 1;
```

### Add Portfolio Items
```sql
INSERT INTO "PortfolioItems" ("ProjectName", "Description", "ImageUrl")
VALUES ('Project Name', 'Project Description', 'img/portfolio/project.jpg');
```

### Add Address Information
```sql
INSERT INTO "Addresses" ("Street", "City", "Number")
VALUES ('123 Main Street', 'Your City', 123);
```

## Troubleshooting

### Connection String Issues
Verify the connection string in `appsettings.json`:
```json
"ConnectionStrings": {
    "mappingPortfolio": "Server=localhost;Port=5432;Database=portfolio;User Id=postgres;Password=postgres;"
}
```

### Database Not Found
Ensure PostgreSQL is running and the database exists:
```bash
psql -U postgres -l | grep portfolio
```

### Port Already in Use
Change the port in `Properties/launchSettings.json` if ports 5119 or 7268 are in use.

## Technologies Used
- **Framework**: ASP.NET Core 8.0
- **Database**: PostgreSQL with Npgsql
- **ORM**: Entity Framework 6.6.0-preview1
- **Frontend**: Bootstrap 5, jQuery, Font Awesome Icons
- **Design Pattern**: Repository Pattern with Dependency Injection

---

**Created**: May 2026
**Author**: Your Name

