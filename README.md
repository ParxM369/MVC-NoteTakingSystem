# Note-Taking System with Audit Microservice

## 1. Project Overview
This project is a full-stack Note-Taking application built with ASP.NET Core MVC. It uses a Microservices architecture to separate core business logic from secondary tasks like audit logging.

## 2. Key Features
- Multi-user authentication (Admin and Normal User roles).
- Role-Based Access Control (Admins can manage all users and notes).
- Image upload support for notes.
- Decentralized Audit Logging (Microservice).

## 3. System Architecture
- NoteTakingSystem (Main App): Handles the UI, User Accounts, and Notes.
- NoteAuditService (Microservice): An independent API running on Port 7000 that records all system actions.

## 4. Setup Instructions

### Prerequisites
- .NET 8.0 SDK installed.

### Step 1: Run the Audit Microservice
1. Open a terminal and go to the 'NoteAuditService' folder.
2. Run the command: 
   dotnet run --urls "http://localhost:7000"
3. Keep this terminal open.

### Step 2: Run the Main Application
1. Open a second terminal and go to the 'NoteTakingSystem' folder.
2. Run the command: 
   dotnet run
3. Open your browser to http://localhost:5000 (or the port shown in the terminal).

## 5. Project Structure
- /Controllers: Contains logic for Notes, Admin, and Account management.
- /Models: Defines User and Note data structures.
- /Views: Contains the HTML/Razor frontend files.
- /NoteAuditService: The independent project for logging.
