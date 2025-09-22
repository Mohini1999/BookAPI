# BookAPI

BookAPI is a simple RESTful API for managing **Books**.  
This API supports CRUD operations: **Add, Update, Delete, Get a single book, Get all books**.

---

## Features

- **Add Book** – Add a new book to the API.
- **Update Book** – Update only the provided fields; Id is an auto-increment primary key.
- **Delete Book** – Delete a book by Id.
- **Get Book** – Retrieve a book by Id.
- **Get All Books** – Retrieve all books.

---

## SOLID Principles Implementation

1. **Single Responsibility Principle (SRP)**  
   - `BookService` handles only business logic.  
   - `BookRepository` handles data storage.

2. **Open/Closed Principle (OCP)**  
   - The API is open for new features (e.g., adding new validation or discount logic)  
     but existing methods do not require modification.

3. **Liskov Substitution Principle (LSP)**  
   - An interface (`IBookService`) is defined so that `BookService` can be easily replaced.

4. **Interface Segregation Principle (ISP)**  
   - Interfaces contain only the required methods, no unnecessary methods.

5. **Dependency Inversion Principle (DIP)**  
   - `BookService` depends on the `IBookRepository` interface, not on a concrete repository.  
   - Dependencies are provided via constructor injection.

---

## Endpoints

| Method | Endpoint       | Description                |
|--------|----------------|----------------------------|
| POST   | /api/books     | Add a new book             |
| PUT    | /api/books     | Update an existing book    |
| PATCH  | /api/books/{id}| Partial update of a book   |
| GET    | /api/books     | Get all books              |
| GET    | /api/books/{id}| Get a book by Id           |
| DELETE | /api/books/{id}| Delete a book by Id        |

---

## Book Model

```csharp
public class Book
{
    public int Id { get; set; } // Auto-increment primary key
    public string Title { get; set; }
    public string Author { get; set; }
    public decimal Price { get; set; }
}
-----
```

## **1. S – Single Responsibility Principle (SRP)**

**Where it’s implemented:**

* `BookController` → Handles only **HTTP requests/responses**, not business logic.
* `BookService` → Handles **business logic** like adding, updating, deleting books.
* `Repository` → Handles **data access** (getting, storing books).

**Impact:**

* Each class has **one reason to change**.

  * `BookController` changes only if API endpoints change.
  * `BookService` changes only if business rules change.
  * `Repository` changes only if data storage changes.
* Improves **readability**, **testability**, and **maintainability**.

---

## **2. O – Open/Closed Principle (OCP)**

**Where it’s implemented:**

* `IBookService` interface allows you to **extend functionality** without modifying existing classes.

  * Example: Later, if you want to add a new type of discount logic for books, you can **extend `BookService`** with a new method or override behavior.

**Impact:**

* Existing code doesn’t need modification.
* Reduces **risk of introducing bugs** in working features.
* Makes your API **scalable for future changes**.

---

## **3. L – Liskov Substitution Principle (LSP)**

**Where it’s implemented:**

* Any class that implements `IBookService` can be used wherever `IBookService` is required.
* For example:

```csharp
IBookService service = new BookService(repository);
```

* You can swap `BookService` with a `MockBookService` for testing without breaking the controller.

**Impact:**

* Promotes **polymorphism**.
* Ensures that all implementations of `IBookService` behave consistently.
* Makes unit testing easier because you can substitute real services with mocks.

---

## **4. I – Interface Segregation Principle (ISP)**

**Where it’s implemented:**

* `IBookService` has only methods relevant to book operations: `AddBook`, `UpdateBook`, `DeleteBook`, `GetBook`, `GetAllBooks`.
* No unnecessary methods are forced on implementing classes.

**Impact:**

* Classes **don’t depend on methods they don’t use**.
* Keeps **interfaces small, clean, and focused**.

---

## **5. D – Dependency Inversion Principle (DIP)**

**Where it’s implemented:**

* `BookController` depends on **interface `IBookService`**, not the concrete `BookService` class.
* `BookService` depends on **repository interface**, not concrete repository.

```csharp
public BookController(IBookService service)
{
    _service = service;
}
```

**Impact:**

* Reduces **tight coupling**.
* Makes it **easy to swap implementations** (e.g., for testing with mock services).
* Enables **better unit testing** and **flexibility in code changes**.

---

### **Summary Table**

| Principle | Where Implemented                  | Impact                                                                     |
| --------- | ---------------------------------- | -------------------------------------------------------------------------- |
| SRP       | Controller, Service, Repository    | Each class has one responsibility → easier to maintain & test              |
| OCP       | Service & Interface                | Can extend without modifying existing code → safe for new features         |
| LSP       | Controller using IBookService      | Any service implementing interface works → supports polymorphism & testing |
| ISP       | IBookService Interface             | Small, focused interface → no unnecessary methods forced                   |
| DIP       | Controller depends on IBookService | Reduces coupling → flexible, testable, maintainable                        |

---

