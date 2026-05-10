# MegaTec Development Task - Documentation (Part C)

## Overview
This project is a Web API built with .NET 10 for managing a personal contact list. The development was divided into two main phases: the core infrastructure (Part A) and a subsequent refactoring phase (Part B) to enhance functionality and search capabilities.

## 1. AI Assistance in Development
As per the task requirements, AI tools (Gemini) were integrated into the development process for the following modules:
* **Reverse Keyboard Search Logic:** Developing the mapping and translation algorithm that converts English keystrokes to Hebrew characters (e.g., "NAV" to "משה").
* [cite_start]**Database Refactoring & Migrations:** Formulating the strategy for splitting the `FullName` field into `FirstName` and `LastName` while maintaining schema integrity and handling existing data structures [cite: 1, 22-23].
* **PDF Generation:** Designing the document layout and data binding for the PDF export feature using the QuestPDF library.

## 2. Code Enhancement Example
During the implementation of the search mechanism, the initial approach used a character-based translation (`char`). Upon AI analysis, this was refactored to a string-based dictionary mapping (`Dictionary<string, string>`).

**Improvement:** This change resolved critical syntax errors caused by special characters (such as the single quote `'` mapped to the 'w' key) and ensured the code is resilient against encoding issues and character literal limitations in C#.

## 3. Architectural Decision
I chose to implement a **Service Layer** pattern by separating the business logic into a dedicated `PersonService` class.

**Rationale:** This approach decouples the data processing and search logic from the `PeopleController`. It ensured that the significant changes required in Part B—such as name splitting, status filtering, and the reverse keyboard algorithm—could be implemented in a centralized location without breaking the API's entry points. This results in a cleaner, more maintainable, and testable codebase (Separation of Concerns).

## 4. How to Run
1. Ensure **SQL Server / LocalDB** is running.
2. Update the connection string in `appsettings.json` if necessary.
3. Run `dotnet ef database update` to apply the migrations.
4. Execute `dotnet run` and navigate to `/swagger` to test the API endpoints.