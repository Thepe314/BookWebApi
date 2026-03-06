using BookWebApi.Data;
using BookWebApi.Models;
using Dapper;
using Microsoft.Data.SqlClient;


namespace BookWebApi.Repository
{
    public class BookRepository : IBookRepository
{
    private readonly DapperContext _context;

    public BookRepository(DapperContext context)
    {
        _context = context;
    }

    //Get all books in a list
    public async Task<IEnumerable<Book>> GetAllBooks()
    {
        var sql = "SELECT * FROM Books";

        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<Book>(sql);
    }

    //Get a book by id
    public async Task<Book?> GetBookById(int id)
    {
        var sql = "SELECT * FROM Books WHERE Id = @Id";

        using var connection = _context.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<Book>(sql, new { Id = id });
    }

    //Create a new book
    public async Task<int> CreateBook(Book book)
    {
        var sql = @"INSERT INTO Books (Title, Author, Genre, Price,Stock, PublishedDate)
                    VALUES (@Title, @Author, @Genre, @Price, @Stock, @PublishedDate);
                    SELECT CAST(SCOPE_IDENTITY() as int);";

        using var connection = _context.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, book);
    }

    //Update a book
    public async Task<bool> UpdateBook(Book book)
    {
        var sql = @"UPDATE Books
                    SET Title = @Title,
                        Author = @Author,
                        Genre = @Genre,
                        Price = @Price,
                        Stock = @Stock,
                        PublishedDate = @PublishedDate
                    WHERE Id = @Id";

        using var connection = _context.CreateConnection();
        var rows = await connection.ExecuteAsync(sql, book);
        return rows > 0;
    }

    //Delete a book
    public async Task<bool> DeleteBook(int id)
    {
        var sql = "DELETE FROM Books WHERE Id = @Id";

        using var connection = _context.CreateConnection();
        var rows = await connection.ExecuteAsync(sql, new { Id = id });
        return rows > 0;
    }

    //Search a book by genre and author
     public async Task<IEnumerable<Book>> SearchBookByGenreAndAuthor(string? genre, string? author)
        {
            var sql = @"SELECT * FROM Books 
            WHERE (@Genre IS NULL OR Genre = @Genre) 
            AND (@Author IS NULL OR Author = @Author)";
            using var connection = _context.CreateConnection();
            return await connection.QueryAsync<Book>(sql, new { genre, author });
        }

    //increase the stock
    public async Task BuyBook(int bookId, int quantity)
    {
        var sql = @"UPDATE Books SET Stock = Stock + @Quantity WHERE Id = @BookId";
        using var connection = _context.CreateConnection();
        await connection.ExecuteAsync(sql, new { BookId = bookId, Quantity = quantity });
    }

    // //Sell
    // public async Task<int> SellBook(int bookId, int quantity)
    // {
    //     //Basically 
    //     using var connection = (SqlConnection)_context.CreateConnection();
    //      await connection.OpenAsync();   

    //     using var transaction = connection.BeginTransaction();

    //     // 1️⃣ Check current stock
    //     var stock = await connection.QuerySingleAsync<int>(
    //         "SELECT Stock FROM Books WHERE Id = @BookId", 
    //         new { BookId = bookId }, 
    //         transaction
    //     );

    //     if (stock < quantity)
    //         throw new InvalidOperationException("Not enough stock to sell.");

    //     // 2️⃣ Reduce stock
    //     await connection.ExecuteAsync(
    //         "UPDATE Books SET Stock = Stock - @Quantity WHERE Id = @BookId",
    //         new { BookId = bookId, Quantity = quantity },
    //         transaction
    //     );

    //     // 3️⃣ Insert sale record
    //     var unitPrice = await connection.QuerySingleAsync<decimal>(
    //         "SELECT Price FROM Books WHERE Id = @BookId",
    //         new { BookId = bookId },
    //         transaction
    //     );

    //     var saleId = await connection.QuerySingleAsync<int>(
    //         @"INSERT INTO BookSales (BookId, Quantity, UnitPrice, SaleDate)
    //         VALUES (@BookId, @Quantity, @UnitPrice, @SaleDate);
    //         SELECT CAST(SCOPE_IDENTITY() AS int);",
    //         new { BookId = bookId, Quantity = quantity, UnitPrice = unitPrice, SaleDate = DateTime.Now },
    //         transaction
    //     );

    //     transaction.Commit();
    //     return saleId;
    // }
    // public async Task<MonthlySalesDto?> GetMonthlySalesSummary(int year, int month)
    // {
    //     var sql = @"SELECT ISNULL(SUM(Quantity), 0) AS TotalQuantitySold, 
    //                     ISNULL(SUM(Quantity * UnitPrice), 0) AS TotalRevenue 
    //                 FROM BookSales 
    //                 WHERE YEAR(SaleDate) = @Year AND MONTH(SaleDate) = @Month";

    //     using var connection = _context.CreateConnection();
    //     return await connection.QueryFirstOrDefaultAsync<MonthlySalesDto>(sql, new { Year = year, Month = month });
    // }


}
    
}


