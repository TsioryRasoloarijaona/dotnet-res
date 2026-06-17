-- Create database if it doesn't exist
CREATE DATABASE IF NOT EXISTS portfolio;

-- Connect to the portfolio database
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

