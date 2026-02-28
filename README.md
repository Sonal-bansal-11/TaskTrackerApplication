# Task Tracker Application

A comprehensive, full-stack web application designed to help users efficiently track, manage, and organize their daily tasks. This project is structured with a clean separation of concerns, featuring a robust backend API and a dynamic, responsive frontend.

## 🛠️ Tech Stack

**Frontend (`TaskTrackerUI`)**
* Framework: Angular 21
* IDE: Visual Studio Code (VS Code)
* Styling: CSS / HTML

**Backend (`TaskTracker.API`)**
* Framework: ASP.NET Core Web API (.NET 8)
* IDE: Visual Studio
* Language: C#
* Database: MySQL / SQL Server (via Entity Framework Core)
* API Documentation: Swagger

## 📂 Folder Structure

The repository is organized into two main projects:

```text
TaskTrackerApplication/
│
├── TaskTracker.API/       # ASP.NET Core Web API backend
│   ├── Controllers/
│   ├── Models/
│   ├── Data/
│   └── appsettings.json
│
├── TaskTrackerUI/         # Angular 21 frontend
│   ├── src/
│   ├── package.json
│   └── angular.json
│
└── README.md              # Project documentation
📋 Prerequisites
Before you begin, ensure you have the following installed on your local machine:

.NET 8.0 SDK

Node.js and npm

Angular CLI (Install globally via npm install -g @angular/cli)

Visual Studio (Highly recommended for running the backend)

VS Code (Highly recommended for frontend development)

A local database server (e.g., MySQL or SQL Server)

🚀 Getting Started
Follow these steps to get both the frontend and backend running on your local development environment.

1. Backend Setup (TaskTracker.API)
Open the TaskTracker.API.sln or the TaskTracker.API folder in Visual Studio.

Open appsettings.json (or appsettings.Development.json) and update the DefaultConnection string with your local database credentials.

Open the Package Manager Console in Visual Studio (Tools > NuGet Package Manager > Package Manager Console) and run the following commands to set up the database:

PowerShell
Add-Migration InitialCreate
Update-Database
Press F5 or click the Run button in Visual Studio to start the API.

The application will launch your browser and automatically open the Swagger UI (e.g., https://localhost:<port>/swagger). You can use Swagger to securely test and interact with all API endpoints without needing external tools like Postman.

2. Frontend Setup (TaskTrackerUI)
Open the TaskTrackerUI folder in VS Code.

Open the integrated terminal in VS Code (Ctrl + ```).

Install the required Node dependencies by running:

Bash
npm install
Start the Angular development server:

Bash
ng serve
Open your web browser and navigate to http://localhost:4200/. The app will automatically reload if you change any of the source files.

🎯 Hackathon / Team Workflow
If contributing to this project as a team:

Clone the repo: git clone <repository-url>

Create a feature branch: git checkout -b feature/your-feature-name

Commit changes: git commit -m "Add some feature"

Push to the branch: git push origin feature/your-feature-name

Open a Pull Request for review.

Ensure your backend runs cleanly with Swagger before submitting any API changes!
