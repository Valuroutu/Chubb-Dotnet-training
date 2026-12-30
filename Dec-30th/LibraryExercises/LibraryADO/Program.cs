using Microsoft.Data.SqlClient;

const string connectionString =
    "Server=localhost;Database=LibraryPracticeDB;Trusted_Connection=True;TrustServerCertificate=True;";

{
    using SqlConnection conn = new(connectionString);
    conn.Open();
    Console.WriteLine($"Connected! State: {conn.State}, Database: {conn.Database}");
}

{
    const string sql = "SELECT Id, Title, Category, AvailableCopies FROM Books ORDER BY Id;";
    using SqlConnection conn = new(connectionString);
    using SqlCommand cmd = new(sql, conn);
    conn.Open();

    using SqlDataReader reader = cmd.ExecuteReader();
    while (reader.Read())
    {
        Console.WriteLine(
            $"ID: {reader.GetInt32(0)} | Title: {reader.GetString(1)} | " +
            $"Category: {reader.GetString(2)} | Copies: {reader.GetInt32(3)}");
    }
}

{
    Console.Write("Enter a category (e.g., Technology, Fiction): ");
    string category = Console.ReadLine()?.Trim() ?? "";

    const string sql = "SELECT Id, Title, Category, AvailableCopies FROM Books WHERE Category = @Category;";
    using SqlConnection conn = new(connectionString);
    using SqlCommand cmd = new(sql, conn);
    cmd.Parameters.AddWithValue("@Category", category);
    conn.Open();

    using SqlDataReader reader = cmd.ExecuteReader();
    bool found = false;
    while (reader.Read())
    {
        found = true;
        Console.WriteLine($"ID: {reader.GetInt32(0)} | Title: {reader.GetString(1)} | Copies: {reader.GetInt32(3)}");
    }
    if (!found) Console.WriteLine("No books found in that category.");
}

int newBookId;
{
    const string sql = @"
        INSERT INTO Books (Title, Category, AvailableCopies)
        VALUES (@Title, @Category, @Copies);";

    using SqlConnection conn = new(connectionString);
    conn.Open();

    using (SqlCommand cmd = new(sql, conn))
    {
        cmd.Parameters.AddWithValue("@Title", "Data Structures");
        cmd.Parameters.AddWithValue("@Category", "Technology");
        cmd.Parameters.AddWithValue("@Copies", 5);

        int rows = cmd.ExecuteNonQuery();
        Console.WriteLine($"Inserted. Rows affected: {rows}");
    }

    using SqlCommand idCmd = new("SELECT CAST(SCOPE_IDENTITY() AS INT);", conn);
    newBookId = (int)idCmd.ExecuteScalar()!;
    Console.WriteLine($"New Book ID: {newBookId}");
}

{
    using SqlConnection conn = new(connectionString);
    conn.Open();

    using (SqlCommand updateCmd = new("UPDATE Books SET AvailableCopies = @Copies WHERE Id = @Id;", conn))
    {
        updateCmd.Parameters.AddWithValue("@Copies", 7);
        updateCmd.Parameters.AddWithValue("@Id", newBookId);
        Console.WriteLine($"Updated rows: {updateCmd.ExecuteNonQuery()}");
    }

    using (SqlCommand deleteCmd = new("DELETE FROM Books WHERE Id = @Id;", conn))
    {
        deleteCmd.Parameters.AddWithValue("@Id", newBookId);
        Console.WriteLine($"Deleted rows: {deleteCmd.ExecuteNonQuery()}");
    }
}

{
    using SqlConnection conn = new(connectionString);
    using SqlCommand cmd = new("SELECT COUNT(*) FROM Books;", conn);
    conn.Open();

    int totalBooks = (int)cmd.ExecuteScalar()!;
    Console.WriteLine($"Total books: {totalBooks}");
}

static void BorrowBook(string connStr, int bookId, string loanCode, string borrower)
{
    using SqlConnection conn = new(connStr);
    conn.Open();
    using SqlTransaction tx = conn.BeginTransaction();

    try
    {
        const string updateSql = @"
            UPDATE Books
            SET AvailableCopies = AvailableCopies - 1
            WHERE Id = @BookId AND AvailableCopies > 0;";

        using (SqlCommand updateCmd = new(updateSql, conn, tx))
        {
            updateCmd.Parameters.AddWithValue("@BookId", bookId);
            if (updateCmd.ExecuteNonQuery() == 0)
                throw new InvalidOperationException("Book not found or no copies available.");
        }

        const string insertSql = @"
            INSERT INTO BookLoans (LoanCode, BookId, Borrower)
            VALUES (@LoanCode, @BookId, @Borrower);";

        using (SqlCommand insertCmd = new(insertSql, conn, tx))
        {
            insertCmd.Parameters.AddWithValue("@LoanCode", loanCode);
            insertCmd.Parameters.AddWithValue("@BookId", bookId);
            insertCmd.Parameters.AddWithValue("@Borrower", borrower);
            insertCmd.ExecuteNonQuery();
        }

        tx.Commit();
        Console.WriteLine($"SUCCESS: Borrowed with {loanCode}. Transaction committed.");
    }
    catch (Exception ex)
    {
        tx.Rollback();
        Console.WriteLine($"FAILED (Rolled back): {ex.Message}");
    }
}

BorrowBook(connectionString, 1, "L003", "Anil");
BorrowBook(connectionString, 1, "L003", "Anil");