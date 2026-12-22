# AI Career Assistant

An AI-powered web app where a user uploads a resume and gets a review, an improved version as a PDF, and job role suggestions that fit their profile.

## Features

- Upload a resume as a PDF and extract its text
- AI analysis: a clean summary, extracted skills, and practical suggestions
- AI improvement: a rewritten resume that uses only facts from the original, with a list of changes
- Download the improved resume as a PDF
- Job role recommendations with a match score, skills to add, and search keywords
- History of uploads, analyses, improved versions and job suggestions saved in a database

## Tech Stack

- Backend: ASP.NET Core Web API (.NET 8)
- Database: SQL Server with Entity Framework Core
- AI: Google Gemini API
- PDF reading: PdfPig
- PDF creation: QuestPDF
- Frontend: Angular (in progress)

## Architecture

The solution has three projects with clean separation:

- CareerAssistant.API: controllers only
- CareerAssistant.Core: entities, DTOs, interfaces and settings
- CareerAssistant.Infrastructure: database context, repositories, and services for AI, PDF reading and PDF creation

The patterns used are the repository pattern, a service layer, DTOs, dependency injection, and a base entity with soft delete.

## API Endpoints

| Method | Endpoint | What it does |
| --- | --- | --- |
| POST | /api/Resumes/upload | Upload a PDF resume |
| GET | /api/Resumes | List uploaded resumes |
| GET | /api/Resumes/{id} | Get one resume |
| POST | /api/Analysis/{resumeId} | Analyze a resume with AI |
| GET | /api/Analysis/resume/{resumeId} | List saved analyses |
| POST | /api/Improve/{resumeId} | Create an improved resume |
| GET | /api/Improve/resume/{resumeId} | List improved versions |
| GET | /api/Improve/{improvedResumeId}/pdf | Download the improved resume as PDF |
| POST | /api/Jobs/{resumeId} | Get job role recommendations |
| GET | /api/Jobs/resume/{resumeId} | List saved recommendations |

## Getting Started

### Requirements

- .NET 8 SDK
- SQL Server or SQL Server Express
- A free Gemini API key from Google AI Studio

### Setup

1. Clone the repository.
2. Set your SQL Server connection string under ConnectionStrings in appsettings.json.
3. Store your Gemini settings in User Secrets, not in the repository. Run this from the API project folder:

   dotnet user-secrets set "Gemini:ApiKey" "YOUR_KEY"
   dotnet user-secrets set "Gemini:Model" "gemini-3.8-flash"
   dotnet user-secrets set "Gemini:BaseUrl" "https://generativelanguage.googleapis.com/v1beta"

4. Create the database by running Update-Database in the Package Manager Console, with the Infrastructure project as the default project.
5. Run the API and open Swagger to try the endpoints.

## Roadmap

- Angular frontend: upload, results and download pages
- City-based search of live job openings
- Compare a resume with a pasted job description
- Login and user accounts

## Author

Raksha Sharma, .NET developer
