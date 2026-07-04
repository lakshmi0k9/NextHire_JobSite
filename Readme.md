# NextHire – Job Portal Web Application

## Overview
**NextHire** is a web-based **Job Portal Application** developed using **ASP.NET MVC 5**, **C#**, **Entity Framework (Database First / EDMX)**, and **SQL Server**.

The application connects **job seekers** and **companies** through a single platform.

### Main Features
- **Users** can:
  - Register and log in
  - Browse all job listings
  - Search jobs by title, skills, location, and experience
  - Apply for jobs
  - Upload resumes
  - Track their applications and application status

- **Companies** can:
  - Register and log in
  - Post new jobs
  - View received applications
  - View uploaded resumes
  - Accept or reject applications

---

## Tech Stack

### Frontend
- HTML
- CSS
- Bootstrap
- Razor Views (`.cshtml`)

### Backend
- ASP.NET MVC 5
- C#

### Database / ORM
- SQL Server
- Entity Framework Database First (EDMX)
- Stored Procedures + LINQ

### Development Tools
- Visual Studio 2022
- SQL Server Management Studio (SSMS)

---

## Architecture
This project follows the **MVC (Model-View-Controller)** architecture.

- **Model** → Handles data classes and database interaction
- **View** → Handles the UI using Razor pages
- **Controller** → Handles user requests, business logic, and communication between Model and View

---

## Modules Implemented

### User Module
- User Registration
- User Login
- Browse / Search Jobs
- Apply for Jobs
- Resume Upload
- My Applications

### Company Module
- Company Registration
- Company Login
- Company Home
- Post Job
- View Applications
- Update Application Status (Accept / Reject)

---

## Database Tables

### 1. LoginTab
Stores login credentials for both users and companies.

**Fields**
- `RegId`
- `UserName`
- `Password`
- `LogType`

---

### 2. UserTab
Stores job seeker details.

**Fields**
- `UserID`
- `RegId`
- `UName`
- other user profile fields

---

### 3. CompanyTab
Stores company details.

**Fields**
- `CmpID`
- `RegId`
- `CName`
- `CLocation`
- `CWebsite`
- `CEmail`
- `CPhone`

---

### 4. JobDetailsTab
Stores jobs posted by companies.

**Fields**
- `JobID`
- `CmpID`
- `JobTitle`
- `JobDesc`
- `ReqSkills`
- `LastDateToApply`
- `JobLocation`
- `Salary`
- `JobStatus`
- `JobExperience`

---

### 5. ApplicationTab
Stores job applications submitted by users.

**Fields**
- `AppID`
- `JobID`
- `UserID`
- `Resume`
- `AppStatus`
- `AppliedDate`

---

## Project Workflow

### User Flow
1. User registers in the portal
2. User logs in
3. User browses/searches job listings
4. User applies for a job
5. User uploads resume
6. User tracks applications in **My Applications**

### Company Flow
1. Company registers in the portal
2. Company logs in
3. Company posts a new job
4. Users apply for the posted jobs
5. Company views received applications
6. Company accepts or rejects applicants

---

## Important Design Logic

### Role-based Login
A common **LoginTab** is used for authentication.

- `LogType = "User"` → redirects to **User Home**
- `LogType = "Company"` → redirects to **Company Home**

### ID Mapping
This project uses:
- `RegID` → common login ID
- `UserID` → actual user table primary key
- `CmpID` → actual company table primary key

`RegID` is stored in session after login, and the corresponding `UserID` or `CmpID` is fetched when needed.

---

## Features Implemented
- Role-based login (User / Company)
- Job posting by companies
- Job search for users
- Resume upload during application
- Duplicate application check
- My Applications page for users
- View Applications page for companies
- Application status update (Accepted / Rejected)

---

## How to Run the Project

1. Clone the repository
2. Open the solution in **Visual Studio 2022**
3. Restore NuGet packages if required
4. Configure the **SQL Server connection string** in `Web.config`
5. Ensure the database, tables, and stored procedures are created in SQL Server
6. Build and run the project

---

## Future Improvements
Possible enhancements for this project:
- Password hashing / stronger security
- Email notifications for application status
- Admin module
- Advanced filtering and pagination
- Better role-based authorization
- Company dashboard analytics
- Resume file type validation

---

## Learning Outcomes
Through this project, I learned:
- ASP.NET MVC architecture
- Entity Framework Database First (EDMX)
- SQL Server integration
- Session handling
- File upload handling
- Stored procedures and LINQ joins
- Role-based navigation and job portal workflow

---

## Author
**Lakshmi Krishna Kumar**  
ASP.NET MVC / C# Academic Project – NextHire Job Portal