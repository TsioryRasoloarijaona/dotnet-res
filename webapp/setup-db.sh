#!/bin/bash

# ============================================
# Portfolio Web App - Database Initialization
# ============================================
# This script sets up the PostgreSQL database
# for the dynamic portfolio application
#
# Prerequisites:
# - PostgreSQL installed and running
# - psql command available
# - User: postgres, Password: postgres
# ============================================

echo "🚀 Starting Portfolio Database Setup..."
echo ""

# Step 1: Check if PostgreSQL is running
echo "✓ Checking PostgreSQL connection..."
psql -U postgres -c "SELECT version();" > /dev/null 2>&1
if [ $? -eq 0 ]; then
    echo "✅ PostgreSQL is running"
else
    echo "❌ PostgreSQL is not running"
    echo "Please start PostgreSQL and try again"
    exit 1
fi

echo ""
echo "✓ Creating database and tables..."
psql -U postgres << EOF
-- Drop existing database if needed (optional)
-- DROP DATABASE IF EXISTS portfolio;

-- Create database
CREATE DATABASE IF NOT EXISTS portfolio;

-- Connect to database and create tables
\c portfolio

-- Create Address table
CREATE TABLE IF NOT EXISTS "Addresses" (
    "Id" SERIAL PRIMARY KEY,
    "Street" VARCHAR(255) NOT NULL,
    "City" VARCHAR(255) NOT NULL,
    "Number" INTEGER NOT NULL
);

-- Create Owner table
CREATE TABLE IF NOT EXISTS "Owners" (
    "Id" SERIAL PRIMARY KEY,
    "FullName" VARCHAR(255) NOT NULL,
    "Profil" VARCHAR(500),
    "Avatar" VARCHAR(500)
);

-- Create PortfolioItem table
CREATE TABLE IF NOT EXISTS "PortfolioItems" (
    "Id" SERIAL PRIMARY KEY,
    "ProjectName" VARCHAR(255) NOT NULL,
    "Description" TEXT,
    "ImageUrl" VARCHAR(500)
);

-- Insert sample owner data
INSERT INTO "Owners" ("FullName", "Profil", "Avatar") 
VALUES ('Ahmed Tartour', 'Full Stack Developer - Web Designer - Software Engineer', 'img/avatar.png')
ON CONFLICT DO NOTHING;

-- Insert sample portfolio items
INSERT INTO "PortfolioItems" ("ProjectName", "Description", "ImageUrl")
VALUES 
    ('School Management System', 'A comprehensive school management system built with ASP.NET Core', 'img/portfolio/ecole.png'),
    ('E-Commerce Platform', 'Full-featured e-commerce platform with payment integration', 'img/portfolio/commercial.png'),
    ('Mobile App UI', 'Modern mobile application user interface design', 'img/portfolio/angry.png')
ON CONFLICT DO NOTHING;
EOF

if [ $? -eq 0 ]; then
    echo "✅ Database setup completed successfully!"
else
    echo "❌ Database setup failed"
    exit 1
fi

echo ""
echo "✓ Verifying data..."
psql -U postgres -d portfolio << EOF
SELECT 'Owners' as table_name, COUNT(*) as record_count FROM "Owners"
UNION ALL
SELECT 'PortfolioItems' as table_name, COUNT(*) as record_count FROM "PortfolioItems"
UNION ALL
SELECT 'Addresses' as table_name, COUNT(*) as record_count FROM "Addresses";
EOF

echo ""
echo "============================================"
echo "✅ Setup Complete!"
echo "============================================"
echo ""
echo "Connection Details:"
echo "  Server: localhost:5432"
echo "  Database: portfolio"
echo "  User: postgres"
echo "  Password: postgres"
echo ""
echo "Next Steps:"
echo "1. Build the application: dotnet build"
echo "2. Run the application: dotnet run"
echo "3. Open: https://localhost:7268"
echo ""
echo "To update owner information:"
echo "  psql -U postgres -d portfolio"
echo "  UPDATE \"Owners\" SET \"FullName\" = 'Your Name' WHERE \"Id\" = 1;"
echo ""

