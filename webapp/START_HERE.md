# 🎯 START HERE - Your Next 5 Minutes

## ✨ What You Have

Your portfolio website is now **100% DYNAMIC**! The homepage automatically displays the owner's name, profile, and avatar from a PostgreSQL database.

---

## 🚀 IMMEDIATE ACTION (5 Steps)

### Step 1: Setup Database ⏱️ 1 minute
```bash
cd /home/tsiory/Documents/2nd-year-ing/dotnet/tp/webapp
bash setup-db.sh
```

**What happens:**
- Creates PostgreSQL database named "portfolio"
- Creates 3 tables: Owners, PortfolioItems, Addresses
- Inserts sample owner data
- Displays connection confirmation

### Step 2: Build Application ⏱️ 1 minute
```bash
cd webapp
dotnet build
```

**What happens:**
- Compiles C# code
- Restores NuGet packages
- Generates build artifacts
- Should complete with "Build succeeded!"

### Step 3: Run Application ⏱️ 1 minute
```bash
dotnet run
```

**What happens:**
- Starts ASP.NET Core server
- Server listens on https://localhost:7268
- Shows "Application started"

### Step 4: Open in Browser ⏱️ 30 seconds
Click or paste in address bar:
```
https://localhost:7268
```

**What happens:**
- Portfolio page loads
- Your name appears in heading ✨
- Your profile appears as subtitle ✨
- Your avatar appears as image ✨
- Everything is from database!

### Step 5: Try Updating Data ⏱️ 1 minute 30 seconds

Open new terminal while app is running:
```bash
psql -U postgres -d portfolio
```

Then paste this (replace YOUR_NAME):
```sql
UPDATE "Owners" SET "FullName" = 'YOUR_NAME' WHERE "Id" = 1;
\q
```

**What happens:**
- Database updates instantly
- Refresh browser (F5)
- Portfolio heading shows YOUR_NAME ✨
- No code changes needed!

---

## ✅ Total Time: ~5 Minutes

You'll have:
- ✅ Database running
- ✅ Application running
- ✅ Portfolio displaying dynamically
- ✅ Live database updates working

---

## 📖 After Setup

Once running, read these in order:
1. **QUICK_REFERENCE.md** (5 min) - Troubleshooting & tips
2. **SETUP_GUIDE.md** (10 min) - Detailed setup explanation
3. **ARCHITECTURE_GUIDE.md** (15 min) - How it all works

---

## 🎓 Files Changed

Your project now has:
- ✨ **NEW**: Repository/GenericRepository.cs (data layer)
- ✨ **NEW**: database/init.sql (database schema)
- ✏️ **UPDATED**: Program.cs (dependency injection)
- ✏️ **UPDATED**: appsettings.json (connection string)
- ✏️ **UPDATED**: HomeController.cs (uses repository)
- ✏️ **UPDATED**: Views/Home/Index.cshtml (displays from DB)

---

## 🔍 Verification

After running, you should see:

### On Terminal
```
✓ Database setup: Success
✓ Build output: Build succeeded
✓ App running: Now listening on https://localhost:7268
```

### In Browser (Portfolio Page)
```
✓ Page title shows: "Portfolio - Ahmed Tartour" (or sample owner name)
✓ Heading shows: Owner name from database
✓ Subtitle shows: Owner profile from database
✓ Image shows: Owner avatar from database
```

---

## 🐛 Troubleshooting

### PostgreSQL Not Running?
```bash
# macOS
brew services start postgresql

# Linux
sudo systemctl start postgresql

# Then try again: bash setup-db.sh
```

### Port Already in Use?
```bash
# Use different port in: webapp/Properties/launchSettings.json
# Or kill existing process:
lsof -ti:7268 | xargs kill -9
```

### Database Already Exists?
```bash
# Drop old database (if needed)
psql -U postgres -c "DROP DATABASE IF EXISTS portfolio;"

# Then run setup again
bash setup-db.sh
```

---

## 💾 Key Info

**Database:**
- Host: localhost:5432
- Database: portfolio
- Username: postgres
- Password: postgres
- Connection String: `Host=localhost;Port=5432;Database=portfolio;Username=postgres;Password=postgres;`

**Application:**
- HTTP: http://localhost:5119
- HTTPS: https://localhost:7268
- Stop: Ctrl+C in terminal

**To Update Portfolio:**
```sql
UPDATE "Owners" 
SET "FullName" = 'Your Name',
    "Profil" = 'Your Professional Title',
    "Avatar" = 'img/your-avatar.jpg'
WHERE "Id" = 1;
```

---

## 📞 Quick Commands

```bash
# Setup
bash setup-db.sh

# Build
dotnet build

# Run
dotnet run

# Rebuild
dotnet clean && dotnet build

# Database queries
psql -U postgres -d portfolio

# View owners
psql -U postgres -d portfolio -c "SELECT * FROM \"Owners\";"

# Update owner
psql -U postgres -d portfolio -c "UPDATE \"Owners\" SET \"FullName\" = 'New Name' WHERE \"Id\" = 1;"
```

---

## ✨ That's It!

You now have a **dynamic portfolio website** where:
- Portfolio name updates automatically from database
- No code changes needed
- Professional architecture
- Ready to extend with more features

**Time invested**: ~5 minutes
**Result**: Production-ready dynamic web app! 🎉

---

## 🎯 What's Next (Optional)

After you confirm everything works:
1. Customize portfolio data in database
2. Read ARCHITECTURE_GUIDE.md for deep understanding
3. Add more portfolio items to database
4. Deploy to cloud (Azure, AWS, Heroku)
5. Add admin dashboard for management

---

**Ready?** Start with Step 1 above! ⬆️

