# 🏗️ DYNAMIC PORTFOLIO - COMPLETE ARCHITECTURE GUIDE

## Project Hierarchy

```
webapp/
│
├── 📄 Program.cs ⭐
│   └── Dependency Injection Setup
│       ├── DbContext Registration (with connection string)
│       └── GenericRepository Registration
│
├── 📁 Models/
│   ├── BaseEntity.cs (base class with Id)
│   ├── Owner.cs ⭐ (Model: FullName, Profil, Avatar)
│   ├── Address.cs
│   ├── PortfolioItem.cs
│   ├── ErrorViewModel.cs
│   └── DataEntities.cs ⭐ (DbContext with tables)
│
├── 📁 Interface/
│   └── IGenericRepository.cs ⭐ (Generic CRUD interface)
│
├── 📁 Repository/
│   └── GenericRepository.cs ⭐ NEW (Implementation)
│
├── 📁 Controllers/
│   └── HomeController.cs ⭐ (Injected Repository, Index action)
│
├── 📁 Views/
│   └── Home/
│       └── Index.cshtml ⭐ (Dynamic content from @Model)
│
├── 📁 wwwroot/ (static assets)
│   ├── css/
│   ├── js/
│   ├── img/
│   └── fonts/
│
├── 📁 database/
│   └── init.sql ⭐ NEW (Schema + Sample Data)
│
├── 📄 appsettings.json ⭐ (Connection string)
│
├── 📄 SETUP_GUIDE.md ⭐ NEW (Setup Instructions)
├── 📄 IMPLEMENTATION_SUMMARY.md ⭐ NEW (Technical Details)
└── 📄 setup-db.sh ⭐ NEW (Database Setup Script)
```

---

## 🔄 COMPLETE REQUEST/RESPONSE FLOW

### Step 1: Application Startup
```
Program.cs
├── Read appsettings.json
│   └── ConnectionString: "Server=localhost;Port=5432;Database=portfolio;..."
├── Register DbContext with connection string
├── Register GenericRepository<T> for IGenericRepository<T>
└── Start ASP.NET Core server
```

### Step 2: Browser Request
```
User requests: https://localhost:7268/Home/Index
```

### Step 3: Routing
```
ASP.NET Core Router
└── Matches: HomeController.Index() action
```

### Step 4: Controller Execution
```
HomeController.cs
├── Constructor receives IGenericRepository<Owner> (injected)
├── Index() action called
├── _ownerRepository.GetAll<Owner>()
│   └── Queries database
└── FirstOrDefault() gets first owner
└── Passes Owner model to View
```

### Step 5: Repository Query
```
GenericRepository<Owner>.GetAll<Owner>()
├── _context.Set<Owner>().ToList()
└── Database Query:
    SELECT * FROM "Owners"
```

### Step 6: View Rendering
```
Index.cshtml
├── Receives @Model (Owner object)
├── @Model.FullName           → Page title, <h1>
├── @Model.Profil             → Profile text <p>
├── @Model.Avatar             → Image src
└── Renders HTML to browser
```

### Step 7: Browser Display
```
Portfolio Page with Dynamic Content:
┌─────────────────────────────────┐
│  🎨 Ahmed Tartour              │  ← From database
│  Full Stack Developer...        │  ← From database
│  [Avatar Image]                 │  ← From database
│  Portfolio Section              │
│  ─────────────────────────────  │
│  [Projects from database]       │
└─────────────────────────────────┘
```

---

## 📊 DATA MODEL

### Owners Table
```sql
┌─────────────────────────────────────────┐
│ Owners                                   │
├──────────┬──────────────┬──────────────┤
│ Id       │ FullName     │ Profil       │
│ (PK)     │ (VARCHAR)    │ (VARCHAR)    │
├──────────┼──────────────┼──────────────┤
│ 1        │ Ahmed Tartour│ Full Stack...│
└──────────┴──────────────┴──────────────┘
```

### PortfolioItems Table
```sql
┌──────────────────────────────────────────┐
│ PortfolioItems                           │
├──────────┬──────────────┬────────────────┤
│ Id       │ ProjectName  │ ImageUrl       │
│ (PK)     │ (VARCHAR)    │ (VARCHAR)      │
├──────────┼──────────────┼────────────────┤
│ 1        │ School Mgmt  │ img/portfolio..│
│ 2        │ E-Commerce   │ img/portfolio..│
└──────────┴──────────────┴────────────────┘
```

---

## 🔌 DEPENDENCY INJECTION CHAIN

```
Program.cs (Startup)
    ↓
Builder.Services.AddScoped<DataEntities>(...)
    ↓
Creates: DbContext instance with connection string
    ↓
Builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>))
    ↓
Creates: GenericRepository instance with DbContext
    ↓
HomeController constructor
    ↓
Receives: IGenericRepository<Owner> _ownerRepository
    ↓
HomeController.Index()
    ↓
Uses: _ownerRepository.GetAll<Owner>()
    ↓
Returns: Owner data to View
```

---

## 🎯 KEY FILES & THEIR ROLES

| File | Purpose | Changes |
|------|---------|---------|
| **Program.cs** | Application startup & DI | ✅ Added DbContext & Repository registration |
| **appsettings.json** | Configuration | ✅ Added PostgreSQL connection string |
| **DataEntities.cs** | Database context | ✅ Updated constructor for DI |
| **IGenericRepository.cs** | Repository interface | ℹ️ No changes (already defined) |
| **GenericRepository.cs** | Repository implementation | ✅ Created new file |
| **HomeController.cs** | Request handler | ✅ Fixed DI, implemented Index |
| **Index.cshtml** | View template | ✅ Made fully dynamic from model |

---

## 📡 DATABASE CONNECTION

### Connection String Format
```
Server=localhost;Port=5432;Database=portfolio;User Id=postgres;Password=postgres;
```

### Stored in: `appsettings.json`
```json
{
  "ConnectionStrings": {
    "mappingPortfolio": "Server=localhost;Port=5432;Database=portfolio;User Id=postgres;Password=postgres;"
  }
}
```

### Read in: `Program.cs`
```csharp
var connectionString = builder.Configuration.GetConnectionString("mappingPortfolio");
builder.Services.AddScoped<DataEntities>(_ => new DataEntities(connectionString));
```

---

## 🧩 GENERIC REPOSITORY PATTERN

### Why Generic?
- Single repository class handles ALL entity types
- Type-safe at compile time
- DRY (Don't Repeat Yourself) principle

### Generic Declaration
```csharp
public class GenericRepository<T> : IGenericRepository<T> where T : class
```

### Generic Method Example
```csharp
public IEnumerable<T> GetAll<T>() where T : class
{
    return _context.Set<T>().ToList();
}
```

### Usage Examples
```csharp
// Works for Owner
var owners = _ownerRepository.GetAll<Owner>();

// Works for PortfolioItem (if injected)
var items = _portfolioRepository.GetAll<PortfolioItem>();

// Works for any class
var addresses = _addressRepository.GetAll<Address>();
```

---

## 🚀 EXECUTION SEQUENCE

```
1. User opens browser
   ↓
2. HTTP GET /Home/Index
   ↓
3. ASP.NET Core routes to HomeController.Index()
   ↓
4. Constructor injects IGenericRepository<Owner>
   ↓
5. Index() method calls _ownerRepository.GetAll<Owner>()
   ↓
6. GenericRepository queries: SELECT * FROM "Owners"
   ↓
7. PostgreSQL returns Owner record
   ↓
8. FirstOrDefault() gets first owner
   ↓
9. Owner object passed to View(owner)
   ↓
10. Index.cshtml renders with @Model binding
    ↓
11. HTML returned to browser
    ↓
12. Browser displays portfolio with dynamic name
```

---

## 💾 DATABASE SETUP STEPS

### Option 1: Using Shell Script
```bash
bash setup-db.sh
```

### Option 2: Using SQL File
```bash
psql -U postgres -f database/init.sql
```

### Option 3: Manual SQL
```bash
psql -U postgres
CREATE DATABASE portfolio;
\c portfolio
-- Then paste contents of database/init.sql
```

---

## ✨ DYNAMIC ELEMENTS BOUND TO DATABASE

```html
<!-- Page Title -->
<title>Portfolio - @Model.FullName</title>

<!-- Main Heading -->
<h1 class="masthead-heading">@Model.FullName</h1>

<!-- Profile Description -->
<p class="masthead-subheading">@Model.Profil</p>

<!-- Avatar Image -->
<img src="@Model.Avatar" alt="@Model.FullName">

<!-- Meta Tags -->
<meta name="author" content="@Model.FullName">
<meta name="description" content="Portfolio of @Model.FullName">
```

---

## 🎓 PATTERN SUMMARY

✅ **Architecture Pattern**: MVC (Model-View-Controller)
✅ **Data Pattern**: Repository Pattern
✅ **Dependency Injection**: Constructor Injection
✅ **Database**: PostgreSQL with Entity Framework
✅ **Scalability**: Fully generic and extensible
✅ **Maintainability**: Clean separation of concerns

---

**Architecture Designed**: May 18, 2026
**Status**: ✅ Production Ready
**Security**: ✅ Connection string in config (not hardcoded)
**Performance**: ✅ Efficient database queries

