# Book Management API

A simple and efficient .NET Web API for managing book inventory with full CRUD (Create, Read, Update, Delete) operations.

## 📖 Description

This is a basic RESTful API built with .NET 9.0 that demonstrates fundamental CRUD operations for book management. It serves as an educational project for learning .NET Web API development, following industry-standard patterns and practices.

### Features
- ✅ Create new books
- ✅ Retrieve all books or specific book by ID
- ✅ Update existing book information
- ✅ Delete books from inventory
- ✅ Auto-generated API documentation with Swagger
- ✅ In-memory data storage (no database required)
- ✅ RESTful design principles

## 🛠️ Installation

### Prerequisites
- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Visual Studio Code](https://code.visualstudio.com/) (recommended)
- [C# extension for VS Code](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csharp)

### Steps
1. **Clone or download** the project to your local machine
2. **Navigate** to the project directory:
   ```bash
   cd BookManagementAPI
Restore dependencies:

bash
dotnet restore
🚀 How to Run the Project
Development Mode
Build the project:

bash
dotnet build
Run the application:

bash
dotnet run
Access the application:

API Documentation: https://localhost:7000/swagger

API Endpoints: https://localhost:7000/api/books

HTTP Alternative: http://localhost:5000

Production Mode
bash
dotnet run --environment Production
📚 API Endpoints
Method	Endpoint	Description	Example Body
GET	/api/books	Get all books	-
GET	/api/books/{id}	Get book by ID	-
POST	/api/books	Create new book	{"title": "Book Name", "author": "Author Name", "isbn": "123-4567890123", "publicationYear": 2024}
PUT	/api/books/{id}	Update book	{"id": 1, "title": "Updated Title", "author": "Updated Author", "isbn": "123-4567890123", "publicationYear": 2024}
DELETE	/api/books/{id}	Delete book	-
🏗️ Project Structure
text
BookManagementAPI/
├── Controllers/           # API controllers
│   └── BooksController.cs
├── Models/               # Data models
│   └── Book.cs
├── Interfaces/           # Abstraction contracts
│   └── IBookRepository.cs
├── Repositories/         # Data access layer
│   └── BookRepository.cs
├── Program.cs           # Application entry point
├── Properties/          # Configuration
│   └── launchSettings.json
└── BookManagementAPI.csproj
🧪 Testing the API
Using Swagger UI
Run the application with dotnet run

Open https://localhost:7000/swagger in your browser

Use the interactive UI to test all endpoints

Using curl (Command Line)
bash
# Get all books
curl -X GET "https://localhost:7000/api/books"

# Get specific book
curl -X GET "https://localhost:7000/api/books/1"

# Create new book
curl -X POST "https://localhost:7000/api/books" \
     -H "Content-Type: application/json" \
     -d '{"title": "New Book", "author": "John Doe", "isbn": "123-4567890123", "publicationYear": 2024}'
🔧 Troubleshooting
Common Issues
Port already in use: Change ports in Properties/launchSettings.json

Build errors: Run dotnet clean and dotnet build

.NET not found: Ensure .NET 9.0 SDK is installed

SSL certificate errors: Use HTTP endpoint (http://localhost:5000) or trust the development certificate

Development Commands
bash
# Clean build artifacts
dotnet clean

# Restore NuGet packages
dotnet restore

# Build project
dotnet build

# Run tests (if any)
dotnet test

# Run with specific environment
dotnet run --environment Development
📦 Dependencies
ASP.NET Core Web API - Web framework

Swashbuckle.AspNetCore - Swagger/OpenAPI documentation

.NET 9.0 - Runtime and SDK

🎯 Learning Outcomes
This project demonstrates:

RESTful API design principles

Dependency Injection in .NET

Repository pattern implementation

Model binding and validation

API documentation with Swagger

CRUD operations in Web API