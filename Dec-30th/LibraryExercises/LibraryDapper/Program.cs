using Dapper;
using LibraryDapper;
using Microsoft.Data.SqlClient;

const string connectionString =
    "Server=localhost;Database=LibraryPracticeDB;Trusted_Connection=True;TrustServerCertificate=True;";

Console.WriteLine("=== Dapper Library Exercises ===\n");

// Exercise 1: Object mapping - retrieve all books
Exercise1_GetAllBooks(connectionString);

// Exercise 2: Read by ID
Console.Write("\nEnter a Book ID to search: ");
if (int.TryParse(Console.ReadLine(), out int searchId))
{
    Exercise2_GetBookById(connectionString, searchId);
}
else
{
    Console.WriteLine("Invalid ID entered.");
}

// Exercise 3: Insert "Computer Networks" (4 copies), then update to 9 copies
int insertedId = Exercise3_InsertAndUpdate(connectionString);

// Exercise 4: Delete the newly added book by ID
Exercise4_DeleteBook(connectionString, insertedId);

// Exercise 5: Asynchronous operations (OpenAsync, QueryAsync, ExecuteAsync)
await Exercise5_AsyncOperations(connectionString);


// ---------------- Exercise Methods ----------------

static void Exercise1_GetAllBooks(string connStr)
{
    Console.WriteLine("--- Exercise 1: All Books (Query<Book>) ---");
    using SqlConnection conn = new(connStr);
    conn.Open();

    var books = conn.Query<Book>("SELECT Id, Title, Category, AvailableCopies FROM Books ORDER BY Id;");
    foreach (var book in books)
    {
        Console.WriteLine($"ID: {book.Id} | Title: {book.Title} | Category: {book.Category} | Copies: {book.AvailableCopies}");
    }
}

static void Exercise2_GetBookById(string connStr, int id)
{
    Console.WriteLine($"\n--- Exercise 2: Find Book ID {id} ---");
    using SqlConnection conn = new(connStr);
    conn.Open();

    const string sql = "SELECT Id, Title, Category, AvailableCopies FROM Books WHERE Id = @Id;";
    Book? book = conn.QueryFirstOrDefault<Book>(sql, new { Id = id });

    if (book is null)
    {
        Console.WriteLine($"No book found with ID {id}.");
    }
    else
    {
        Console.WriteLine($"Found -> ID: {book.Id} | Title: {book.Title} | Category: {book.Category} | Copies: {book.AvailableCopies}");
    }
}

static int Exercise3_InsertAndUpdate(string connStr)
{
    Console.WriteLine("\n--- Exercise 3: Insert and Update (Execute) ---");
    using SqlConnection conn = new(connStr);
    conn.Open();

    // Insert
    const string insertSql = @"
        INSERT INTO Books (Title, Category, AvailableCopies)
        VALUES (@Title, @Category, @AvailableCopies);";

    int insertedRows = conn.Execute(insertSql, new
    {
        Title = "Computer Networks",
        Category = "Technology",
        AvailableCopies = 4
    });
    Console.WriteLine($"Inserted 'Computer Networks'. Rows affected: {insertedRows}");

    // Get the new ID so we can update and delete only this row
    int newId = conn.ExecuteScalar<int>("SELECT CAST(SCOPE_IDENTITY() AS INT);");

    // Update
    const string updateSql = "UPDATE Books SET AvailableCopies = @Copies WHERE Id = @Id;";
    int updatedRows = conn.Execute(updateSql, new { Copies = 9, Id = newId });
    Console.WriteLine($"Updated Book ID {newId} to 9 copies. Rows affected: {updatedRows}");

    return newId;
}

static void Exercise4_DeleteBook(string connStr, int bookId)
{
    Console.WriteLine("\n--- Exercise 4: Delete Book (Execute) ---");
    using SqlConnection conn = new(connStr);
    conn.Open();

    const string deleteSql = "DELETE FROM Books WHERE Id = @Id;";
    int deletedRows = conn.Execute(deleteSql, new { Id = bookId });
    Console.WriteLine($"Deleted Book ID {bookId}. Rows affected: {deletedRows}");
}

static async Task Exercise5_AsyncOperations(string connStr)
{
    Console.WriteLine("\n--- Exercise 5: Async Operations ---");
    await using SqlConnection conn = new(connStr);
    await conn.OpenAsync();

    // Add "Nature Guide" asynchronously
    const string insertSql = @"
        INSERT INTO Books (Title, Category, AvailableCopies)
        VALUES (@Title, @Category, @AvailableCopies);";

    int rows = await conn.ExecuteAsync(insertSql, new
    {
        Title = "Nature Guide",
        Category = "Science",
        AvailableCopies = 3
    });
    Console.WriteLine($"Async inserted 'Nature Guide'. Rows affected: {rows}");

    // Display all books asynchronously
    const string selectSql = "SELECT Id, Title, Category, AvailableCopies FROM Books ORDER BY Id;";
    var books = await conn.QueryAsync<Book>(selectSql);

    Console.WriteLine("Books after async insert:");
    foreach (var book in books)
    {
        Console.WriteLine($"ID: {book.Id} | Title: {book.Title} | Category: {book.Category} | Copies: {book.AvailableCopies}");
    }
}