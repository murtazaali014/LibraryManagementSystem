
Library Management System – .NET 8 Web API
==========================================

A simple Library Management System Web API built using .NET 8, Entity Framework Core, and SQL Server.
It supports managing Books, Members, and operations such as Borrow and Return.

------------------------------------------------------------
FEATURES
------------------------------------------------------------
- RESTful API built with ASP.NET Core Web API
- Entity Framework Core for database access
- SQL Server (LocalDB or Express) support
- Follows Object-Oriented Programming (OOP) principles
- Swagger UI for API testing

------------------------------------------------------------
SETUP INSTRUCTIONS
------------------------------------------------------------
1. Clone the repository:
   git clone https://github.com/yourusername/LibraryManagementSystem.git
   cd LibraryManagementSystem

2. Update the database connection in appsettings.json:
   "ConnectionStrings": {
     "DefaultConnection": "Server=<place your server name>;Database=LibraryDB;Trusted_Connection=True;TrustServerCertificate=True"
   }

3. Run EF Core migrations:
   dotnet tool install --global dotnet-ef
   dotnet ef migrations add InitialCreate
   dotnet ef database update

4. Run the API:
   dotnet run

Open in browser:
https://localhost:57911/swagger

------------------------------------------------------------
API ENDPOINTS
------------------------------------------------------------
1. BOOKS
------------------------------------------------------------
POST /api/books         - Add a new book
GET /api/books          - Get all books
GET /api/books/{id}     - Get book by ID
PUT /api/books/{id}     - Update book
DELETE /api/books/{id}  - Delete book
POST /api/books/{bookId}/borrow/{memberId} - Borrow a book
POST /api/books/{bookId}/return             - Return a book

Example - Add Book Request Body:
{
  "title": "The Pragmatic Programmer",
  "author": "Andrew Hunt, David Thomas",
  "isbn": "978-0201616224",
  "isAvailable": true
}

------------------------------------------------------------
2. MEMBERS
------------------------------------------------------------
POST /api/members       - Add a new member
GET /api/members        - Get all members
GET /api/members/{id}   - Get member by ID
PUT /api/members/{id}   - Update member
DELETE /api/members/{id}- Delete member

Example - Add Member Request Body:
{
  "name": "John Doe",
  "email": "john.doe@example.com"
}

------------------------------------------------------------
EXAMPLE FLOW
------------------------------------------------------------
1. Add a Member
2. Add a Book
3. Borrow the Book: POST /api/books/{bookId}/borrow/{memberId}
4. Return the Book: POST /api/books/{bookId}/return

------------------------------------------------------------
ERROR RESPONSES
------------------------------------------------------------
{
  "status": 404,
  "message": "Book not found"
}

{
  "status": 400,
  "message": "Book is already borrowed"
}

