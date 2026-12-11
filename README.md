
# RACEDAY SYSTEM PLANNING AND DATABASE PART 1 

## All the work for Part 1 is on the "Main" branch
## Overview
Welcome to the official overview of the RaceDay system project. This documentation provides a comprehensive guide to the system's development lifecycle which coveres architectural planning, API design, database implementation and the automated repository validation (CI/CD) pipeline.

## Project Structure and Sections

### Section A: Entity Relationship Diagram
This section outlines the foundational architecture of the RaceDay system which makes use of an Entity Relationship Diagram (ERD) (`SectionAERD.drawio.png`) to plan the core data entities, attributes, cardinalities and the relational constraints prior to implementation which makes sure of the structural integrity and normalization.

### Section B: API Endpoint Plan
This section is contained within the  `SectionBAPIPlan.md`, which details the functional integration plans and technical specifications for the backend services which outlines the planned endpoints, request/response payloads and the operational workflows required for smooth client-server interaction.

### Section C: SQL Database Script
This section covers the physical database deployment and setup. The core script (`SectionCDatabaseScript.sql`) builds the database environment from scratch, enforces strict referential integrity constraints, manages database reset logic and seeds the necessary sample data for testing.

**This is to show that the SQL script runs successfully:**

<img width="1472" height="408" alt="Screenshot 2026-09-20 202456" src="https://github.com/user-attachments/assets/f36d8fdd-b586-4b14-b530-05ed8354c584" />

## CI/CD GitHub Actions Workflow

To make sure of ongoing repository compliance and prevent any structural errors, this project implements a continuous integration workflow by using **GitHub Actions**.

* **Validation Process:** The workflow automatically evaluates the repository structure on every push and pull request to verify layout integrity[cite: 3].
* **Integrity Checks:** The pipeline programmatically confirms that the `/docs` directory is present and verifies that the core database script (`SectionCDatabaseScript.sql`) is correctly located[cite: 3].
* **Build Status:** Below is the verification of a successful which passes the workflow execution:

* **This is the Successful Green Build:**
> <p align="center">
  <img width="1420" height="277" alt="Screenshot 1" src="https://github.com/user-attachments/assets/9a04ceb0-f82a-46fa-93eb-879ff0cf1d79" />
  <br/><br/>
  <img width="1866" height="548" alt="Screenshot 2" src="https://github.com/user-attachments/assets/e4a316ca-099e-488d-a23d-b8ac0b98201b" />
</p>

## YouTube Video Demonstration Link
Below is the YouTube Link which displays and explains my work throughly on what I have done for this part of the POE:

https://youtu.be/dwgi1tixhxk

## Reference List

* **Connolly, T.M. and Begg, C.E. (2015)** *Database systems: a practical approach to design, implementation, and management*. 6th edn. Harlow: Pearson. [Online].Available at: https://www.pearson.com [Accessed: 16 September 2026]
* **draw.io (2026)** *Flowchart maker and online diagram software*. [Online].Available at: https://app.diagrams.net/ [Accessed: 15 September 2026]
* **Elmasri, R. and Navathe, S.B. (2016)** *Fundamentals of database systems*. 7th edn. Boston: Pearson. [Online].Available at: https://www.pearson.com [Accessed: 19 September 2026]
* **OpenAI (2023)** *ChatGPT (Mar 14 version)* [Large language model]. [Online].Available at: https://chat.openai.com/chat [Accessed: 19 September 2026]
* **Pressman, R.S. and Maxim, B.R. (2020)** *Software engineering: a practitioner's approach*. 9th edn. New York: McGraw-Hill Education. [Online].Available at: https://www.mheducation.com [Accessed: 18 September 2026]

# RACEDAY RESTFUL API DEVELOPMENT PART 2

## All the work for Part 2 is on the "Part2-API" branch not on the "Main" branch
---

## CI/CD GitHub Actions Workflow
The automated GitHub Actions workflow first failed then I fixed the error which led to them being successful. The purpose of them is to build the project and runs all unit tests on every push.

This is the successful build screenshot
<img width="1438" height="232" alt="Screenshot 2026-10-15 150916" src="https://github.com/user-attachments/assets/e9dc49f8-c433-4066-8af5-50c5493adaeb" />

---

## User Roles Description
The application implements Role-Based Access Control (RBAC) across two distinct user roles:

1. **Administrator (Admin)**
   - **Permissions:** Full read, write, update and delete access.
   - **Responsibilities:** Managing race events, configuring system settings and assigning user roles.

2. **Standard User / Participant**
   - **Permissions:** Read-only and limited submission access.
   - **Responsibilities:** Viewing race schedules, event details and managing personal participant profiles.

---

## Setup and Run Instructions

1. **Clone and Checkout Branch**
   ```bash
   git clone [https://github.com/YOUR_USERNAME/prog6212-2026-poe-st10444722.git](https://github.com/YOUR_USERNAME/prog6212-2026-poe-st10444722.git)
   cd prog6212-2026-poe-st10444722
   git checkout Part2-API
   
2. Navigate and Build:
  * **"cd RaceDayAPI"**
  * **"dotnet restore"**
  * **"dotnet build --configuration Release"**

3. Run Automated Tests:
   * **"dotnet test --verbosity normal"**

4. Run the Application:
   * **"dotnet run"**
   
---
   
## YouTube Video Demonstration Link

Below is the YouTube Link which displays and explains my work throughly on what I have done for this part of the POE:

https://youtu.be/gOPFlduAR-Y 

---

## Reference List

* **Microsoft Learn. (2026)** *ASP.NET Core web API documentation with Swagger / OpenAPI. [Online]. Available at: https://learn.microsoft.com/enus/aspnet/core/tutorials/web-api-help-pages-using-swagger
[Accessed: 14 October 2026].

* **Microsoft Learn. (2026)** *Controller action return types in ASP.NET Core Web API. [Online]. Available at: https://learn.microsoft.com/en-us/aspnet/core/web-api/action-return-types
[Accessed: 15 October 2026].

* **Microsoft Learn. (2026)** *Create web APIs with ASP.NET Core. [Online]. Available at: https://learn.microsoft.com/en-us/aspnet/core/web-api/
[Accessed: 14 October 2026]

* **Microsoft Learn. (2026)** *Integration tests in ASP.NET Core. [Online]. Available at: https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests [Accessed: 15 October 2026]

* **Microsoft Learn. (2026)** *Overview of ASP.NET Core Authentication. [Online]. Available at: https://learn.microsoft.com/en-us/aspnet/core/security/authentication/
[Accessed: 14 October 2026]

* **Microsoft Learn. (2026)** *Overview of Entity Framework Core. [Online]. Available at: https://learn.microsoft.com/en-us/ef/core/
[Accessed: 14 October 2026]

* **Microsoft Learn. (2026)** *Password Hashing in ASP.NET Core. [Online]. Available at: https://learn.microsoft.com/en-us/aspnet/core/security/data-protection/consumer-apis/password-hashing
[Accessed: 15 October 2026]

* **Microsoft Learn. (2026)** *Role-based authorization in ASP.NET Core. [Online]. Available at: https://learn.microsoft.com/en-us/aspnet/core/security/authorization/roles
[Accessed: 15 October 2026].

* **Microsoft Learn. (2026)** *Tutorial: Get started with EF Core in an ASP.NET Core Web API. [Online]. Available at: https://learn.microsoft.com/en-us/ef/core/get-started/aspnetcore/new-db
[Accessed: 14 October 2026]

* **OpenAI (2023)** *ChatGPT (Mar 14 version)* [Large language model]. [Online].Available at: https://chat.openai.com/chat
[Accessed: 19 September 2026]

* **Swashbuckle.AspNetCore. (2026)** *GitHub Repository - Swagger for ASP.NET Core. [Online]. Available at: https://github.com/domaindrivendev/Swashbuckle.AspNetCore
[Accessed: 14 October 2026]

* **Xunit.net. (2026)** *xUnit.net - Documentation. [Online]. Available at: https://xunit.net/docs/getting-started/netcore/cmd
[Accessed: 15 October 2026]

# AUTOMATION OF WEB APPLICATION PART 3

This is the part 3 of the RaceDay event management system. It builds on the ASP.NET Core MVC Web Application and ASP.NET Core Web API backend which includes the full file management like banner image uploads, RESTful data transfer handling and database schema synchronizations.

## Implemented Features & Technical Scope

### MVC Application Setup
* **Decoupled Architecture:** I created an ASP.NET Core MVC client application that relies only on the REST API for data retrieval and persistence.
* **No Direct DB Access:** I made sure of zero direct database connections or duplicated business logic inside the MVC project.

### Authentication & Role-Based Navigation
* **User Authentication:** I integrated registration and login flows through the REST API.
* **Session Management:** Persisted authenticated user state and assigned roles across sessions.
* **Role-Based Access Control (RBAC):** Guarded protected routes to prevent unauthenticated access and tailored navigation items based on user roles (`Organiser` vs. `Participant`).

### Organiser Interface
* **Organiser Dashboard:** This is for the summary view which displays the total events created, enrolment statistics and upcoming race dates.
* **Event Management (CRUD):** This is the full management features to create, edit and delete events with fields for name, description, date, location, distance and event type.
* **Banner Image Uploads:** This is the form support which allows organizers to upload event banners during event creation and editing.
* **Category Management:** This is for the interface to configure age or distance categories and pricing per event.
* **Enrolment Tracking:** The view is to list all the enrolled participants for a specific event which includes the selected categories and status.
* **Results Processing:** This is the portal to record and publish official finish times and finishing positions after race completion.

### Participant Interface
* **Event Discovery:** This is for the home page which shows upcoming events with search and filtering capabilities.
* **Event Details & Enrolment:** This is for the detailed event pages which display the available categories with immediate race enrolment.
* **Personal Enrolments & History:** This is for the dedicated views showing personal enrolment statuses and complete race history with recorded finish times and overall finishing rank.
* **Profile Management:** This is for the profile section where participants can update personal details and upload a profile picture.

### Media & Storage Handling
* **API File Processing:** All image uploads are handled directly through the REST API rather than the MVC client.
* **Cloud/Blob Storage Integration:** It is for the processed uploaded files and stored media URLs for rendering across detail pages.

## Dockerfile and Container Instructions

Below is the complete `Dockerfile` which is configured at the repository root to containerize the application:

```dockerfile
# Stage 1: Build & Publish
FROM [mcr.microsoft.com/dotnet/sdk:8.0](https://mcr.microsoft.com/dotnet/sdk:8.0) AS build
WORKDIR /app

# Copy solution and project files for dependency caching
COPY RaceDayAPI.slnx ./
COPY RaceDayAPI/RaceDayAPI.csproj RaceDayAPI/
COPY RaceDay.Web/RaceDay.Web.csproj RaceDay.Web/
COPY RaceDayAPI.Tests/RaceDayAPI.Tests.csproj RaceDayAPI.Tests/

# Restore dependencies
RUN dotnet restore RaceDayAPI.slnx

# Copy the remaining source code
COPY . .

# Build and publish the MVC Web application
WORKDIR /app/RaceDay.Web
RUN dotnet publish -c Release -o /app/publish --no-restore

# Stage 2: Runtime Image
FROM [mcr.microsoft.com/dotnet/aspnet:8.0](https://mcr.microsoft.com/dotnet/aspnet:8.0) AS runtime
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "RaceDay.Web.dll"]
```

### Running with Docker

To build and run the MVC web application inside a Docker container so that it behaves identically to your local environment, open your terminal in the project root directory and execute the following commands:

1. How to build and run docker locally:
docker build -t raceday-web -f Dockerfile 

2. Run the docker container:
docker run -d -p 8080:8080 --name raceday-container raceday-web

   ###  UI Design & User Experience
* **Branded Theme:** I designed a modern, sporting aesthetic which meets the RaceDay brand guidelines.
* **Responsive Layout:** I built using Bootstrap to make sure of smooth rendering on desktop and mobile devices.
* **Status Badging & UX:** I applied distinct, color-coded badges for enrolment statuses and implemented graceful error handling to hide raw exceptions from users.

## CI/CD GitHub Actions Workflow

The automated GitHub Actions workflow first failed then I fixed the error which led to them being successful. The purpose of them is to build the project and runs all unit tests on every push.

These are the successful build screenshots:

<img width="1867" height="565" alt="Screenshot 2026-11-01 120416" src="https://github.com/user-attachments/assets/3368203b-67cd-417d-8a34-e5edb2f82856" />

<img width="1865" height="898" alt="Screenshot 2026-11-01 120358" src="https://github.com/user-attachments/assets/764bdec3-832a-40f1-92a8-e3e12ff4057d" />

## YouTube Video Demonstration Link

Below is the YouTube Link which displays and explains my work throughly on what I have done for this part of the POE:

https://youtu.be/l1XlX8okZqc

## Reference List

* **Docker, (2024)** *Docker documentation: Containerize an ASP.NET Core application*. [Online].Available
at: https://docs.docker.com/language/dotnet/containerize/
[Accessed 30 October 2026]

* **Microsoft, (2026)** *Filtering, sorting, and paging in ASP.NET Core MVC. Microsoft Learn. [Online].Available
at: https://learn.microsoft.com/en-us/aspnet/core/data/ef-mvc/sort-filter-page
[Accessed 30 October 2026]

* **Microsoft, (2026)** *File uploads in ASP.NET Core MVC. Microsoft Learn.[Online].Available
at: https://learn.microsoft.com/en-us/aspnet/core/mvc/models/file-uploads
[Accessed 30 October 2026]

* **Microsoft, (2026)** *HttpClient Class (System.Net.Http). Microsoft Learn. [Online].Available
at: https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient?view=net-10.0
[Accessed: 09 November 2026]

* **Microsoft, (2026)** *Host and deploy ASP.NET Core with Docker*. Microsoft Learn. [Online].Available
at: https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/docker/
[Accessed 30 October 2026]

* **OpenAI (2023)** *ChatGPT (Mar 14 version) [Large language model]. [Online].Available at: https://chat.openai.com/chat
[Accessed: 09 November 2026]

* **W3Schools. (n.d.)** *CSS Colors. [Online].Available at: https://www.w3schools.com/cssref/css_colors.php
[Accessed 01 November 2026]

* **Walther,S. (2026)** *ASP.NET MVC Controller Overview (C#). Microsoft Learn. [Online].Available
at: https://learn.microsoft.com/en-us/aspnet/mvc/overview/older-versions-1/controllers-and-routing/aspnet-mvc-controllers-overview-cs
[Accessed: 30 October 2026]

* **YouTube (Feb 19, 2024)** *23. Creating a New Controller and a View in ASP.NET MVC. [Online].
Available at: https://www.youtube.com/watch?v=uaHwOu5pQgA
[Accessed: 30 October 2026]

* **YouTube ( Feb 1, 2023)** *C# Razor Pages - Complete Tutorial. [Online].Available at: https://www.youtube.com/watch?v=pmWFzzU_NB4
[Accessed: 09 November 2026]
