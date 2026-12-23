-- =========================================================================
-- Visual Programming Lab Project: Blood Bank Management System
-- Authors: Muneeb Sajjad (221045) & Ahmed Zia Khan (221058)
-- Supervisor: Ma'am Eman Fatima
-- Database Setup Script (Schema & Seed Data)
-- =========================================================================

-- 1. Create Database if not exists
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'BloodBankDB')
BEGIN
    CREATE DATABASE BloodBankDB;
END
GO

USE BloodBankDB;
GO

-- 2. Drop existing tables if re-running (in reverse FK order)
IF OBJECT_ID('dbo.tbl_donors', 'U') IS NOT NULL 
    DROP TABLE dbo.tbl_donors;
GO

IF OBJECT_ID('dbo.tbl_users', 'U') IS NOT NULL 
    DROP TABLE dbo.tbl_users;
GO

-- 3. Create Users Table (Authentication & User Management)
CREATE TABLE dbo.tbl_users (
    user_id     INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    full_name   NVARCHAR(100)     NOT NULL,
    username    NVARCHAR(50)      NOT NULL UNIQUE,
    email       NVARCHAR(100)     NOT NULL,
    password    NVARCHAR(255)     NOT NULL,
    contact     NVARCHAR(30)      NULL,
    address     NVARCHAR(255)     NULL,
    user_type   NVARCHAR(20)      NOT NULL DEFAULT 'Staff', -- 'Admin' or 'Staff'
    added_date  DATETIME          NOT NULL DEFAULT GETDATE()
);
GO

-- 4. Create Donors Table (Donor Management & Blood Inventory Tracking)
CREATE TABLE dbo.tbl_donors (
    donor_id           INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    first_name         NVARCHAR(50)      NOT NULL,
    last_name          NVARCHAR(50)      NOT NULL,
    email              NVARCHAR(100)     NULL,
    contact            NVARCHAR(30)      NOT NULL,
    gender             NVARCHAR(15)      NOT NULL,
    address            NVARCHAR(255)     NULL,
    blood_group        NVARCHAR(10)      NOT NULL, -- 'O+', 'O-', 'A+', 'A-', 'B+', 'B-', 'AB+', 'AB-'
    age                INT               NULL,
    last_donation_date DATE              NULL,
    added_date         DATETIME          NOT NULL DEFAULT GETDATE(),
    added_by           INT               NULL,
    CONSTRAINT FK_tbl_donors_tbl_users FOREIGN KEY (added_by) REFERENCES dbo.tbl_users(user_id) ON DELETE SET NULL
);
GO

-- 5. Create Indexes for fast searching & performance
CREATE NONCLUSTERED INDEX IX_tbl_users_username ON dbo.tbl_users(username);
CREATE NONCLUSTERED INDEX IX_tbl_donors_blood_group ON dbo.tbl_donors(blood_group);
CREATE NONCLUSTERED INDEX IX_tbl_donors_contact ON dbo.tbl_donors(contact);
GO

-- 6. Insert Default / Seed Users (Password: admin123 and staff123)
-- Both plain text & SHA256 supported by application DAL
INSERT INTO dbo.tbl_users (full_name, username, email, password, contact, address, user_type, added_date)
VALUES 
(N'Muneeb Sajjad (Admin)', N'admin', N'muneeb@bloodbank.org', N'admin123', N'0300-1234567', N'Air University, Islamabad', N'Admin', GETDATE()),
(N'Ahmed Zia Khan (Staff)', N'staff', N'ahmed@bloodbank.org', N'staff123', N'0312-9876543', N'Air University, Islamabad', N'Staff', GETDATE()),
(N'Dr. Sarah Malik', N'dr.sarah', N'sarah.malik@hospital.org', N'sarah123', N'0333-5551212', N'Sector F-8, Islamabad', N'Staff', GETDATE());
GO

-- 7. Insert Initial Donor Seed Data
INSERT INTO dbo.tbl_donors (first_name, last_name, email, contact, gender, address, blood_group, age, last_donation_date, added_date, added_by)
VALUES
(N'Hamza', N'Ali', N'hamza.ali@email.com', N'0301-4455667', N'Male', N'G-9/1, Islamabad', N'O+', 24, '2026-08-15', GETDATE(), 1),
(N'Fatima', N'Zahra', N'fatima.z@email.com', N'0321-1122334', N'Female', N'F-10/2, Islamabad', N'A+', 22, '2026-09-01', GETDATE(), 1),
(N'Usman', N'Tariq', N'usman.t@email.com', N'0345-9988776', N'Male', N'Rawalpindi Saddar', N'B+', 28, '2026-07-20', GETDATE(), 2),
(N'Ayesha', N'Rehman', N'ayesha.r@email.com', N'0313-7766554', N'Female', N'Bahria Town, Rawalpindi', N'AB+', 26, '2026-06-10', GETDATE(), 1),
(N'Bilal', N'Hussain', N'bilal.h@email.com', N'0300-3344556', N'Male', N'I-8/3, Islamabad', N'O-', 31, '2026-05-18', GETDATE(), 2),
(N'Zainab', N'Bibi', N'zainab.b@email.com', N'0334-2233445', N'Female', N'Chaklala Scheme 3', N'A-', 25, '2026-10-02', GETDATE(), 1),
(N'Kashif', N'Mehmood', N'kashif.m@email.com', N'0302-6677889', N'Male', N'PWD Islamabad', N'B-', 34, '2026-09-12', GETDATE(), 2),
(N'Maryam', N'Nawaz', N'maryam.n@email.com', N'0315-8899001', N'Female', N'DHA Phase 2, Islamabad', N'AB-', 23, '2026-08-25', GETDATE(), 1),
(N'Omer', N'Farooq', N'omer.f@email.com', N'0323-4433221', N'Male', N'G-11/4, Islamabad', N'O+', 29, '2026-04-14', GETDATE(), 2),
(N'Hina', N'Altaf', N'hina.a@email.com', N'0346-5544332', N'Female', N'Soan Gardens, Islamabad', N'A+', 27, '2026-03-30', GETDATE(), 1);
GO

-- Verification query
SELECT 'Total Users' AS [Entity], COUNT(*) AS [Count] FROM dbo.tbl_users
UNION ALL
SELECT 'Total Donors', COUNT(*) FROM dbo.tbl_donors;
GO

