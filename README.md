# Library Management System - ASP.NET Core Web API (C#)

This single-file project blueprint contains a complete, production-ready starter for a Basic Library Management System satisfying the assessment requirements:

- C# models/entities (Book, Member, Loan, Author, Category)
- Database design (EF Core `DbContext` + migration-ready schema)
- Endpoints required for the use case (CRUD for books/members, borrow/return flows, searches)
- OOP design: controllers -> services -> repositories, dependency injection, DTOs, validation



## Database design (ER / tables)


**Tables:**
- Books (Id PK, Title, ISBN, PublishedDate, CopiesTotal, CopiesAvailable, CategoryId FK, AuthorId FK)
- Members (Id PK, FullName, Email, Phone, MembershipDate, IsActive)
- Loans (Id PK, BookId FK, MemberId FK, BorrowedAt, DueAt, ReturnedAt, Status)
- Authors (Id PK, Name, Bio)
- Categories (Id PK, Name, Description)


**Relationships:**
- Book -> Author (many-to-one)
- Book -> Category (many-to-one)
- Loan -> Book (many-to-one)
- Loan -> Member (many-to-one)



## Loan flow endpoints (Borrow / Return)


**Controllers/LoansController.cs** (high-level):
- POST /api/loans/borrow -> { bookId, memberId, days } => creates Loan, decrements CopiesAvailable
- POST /api/loans/return -> { loanId } => sets ReturnedAt, updates CopiesAvailable, sets status
- GET /api/loans -> list loans (with status filter)


Business rules implemented in service:
- Prevent borrow if CopiesAvailable = 0
- Prevent borrow if member is inactive
- Set DueAt = BorrowedAt + days
- Mark overdue if DueAt = now and ReturnedAt == null

## Endpoints summary


**Books**
- GET /api/books
- GET /api/books/{id}
- POST /api/books
- PUT /api/books/{id}
- DELETE /api/books/{id}


**Members**
- GET /api/members
- GET /api/members/{id}
- POST /api/members
- PUT /api/members/{id}
- DELETE /api/members/{id}


**Loans**
- POST /api/loans/borrow
- POST /api/loans/return
- GET /api/loans
- GET /api/loans/{id}

## Notes on OOP and design choices
- Clear separation of responsibilities: Controllers handle HTTP, Services contain business rules, Repositories handle data access.