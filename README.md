# 📁 DotNet-Base64FileUploader

A simple and efficient **ASP.NET Core 8.0** web application for uploading and downloading files using **Base64 encoding**.  
This project demonstrates how to convert uploaded files into Base64 strings, store them in a **SQL Server database**, and allow users to download them later by decoding back to the original file format.

---

## 🚀 Features

- 🧩 Upload files of any type (PDF, DOCX, PNG, etc.)
- 🔐 Store file data as Base64 in SQL Server
- 📤 Download stored files in their original format
- 💾 Retrieve uploaded file list by ID and name
- ⚙️ Configurable database connection via `appsettings.json`
- 🧱 Built using clean and simple .NET architecture

---

## 🛠️ Tech Stack

| Category | Technology |
|-----------|-------------|
| Framework | .NET 8.0 |
| Language | C# |
| Database | SQL Server |
| ORM | ADO.NET |
| UI/Testing | Swagger (OpenAPI) |
| IDE | Visual Studio 2022 |

---

## 🧱 2. Database Setup

Open **SQL Server Management Studio (SSMS)** and run the following SQL commands:

```sql
CREATE DATABASE FileUploadDB;
GO

USE FileUploadDB;
GO

CREATE TABLE UploadedFiles (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    FileName VARCHAR(255) NOT NULL,
    ContentType VARCHAR(100) NOT NULL,
    FileBase64 VARCHAR(MAX) NOT NULL,
    UploadedDate DATETIME DEFAULT GETDATE()
);
GO
