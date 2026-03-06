using BookWebApi.Models;

namespace BookWebApi.Repository
{
    public interface IBookRepository
{
    Task<IEnumerable<Book>> GetAllBooks();
    Task<Book?> GetBookById(int id);
    Task<int> CreateBook(Book book);
    Task<bool> UpdateBook(Book book);
    Task<bool> DeleteBook(int id);
    Task<IEnumerable<Book>> SearchBookByGenreAndAuthor(string? genre, string? author);
    Task BuyBook(int bookId, int quantity);
    
    // Task<int> SellBook(int bookId, int quantity);
    // Task<MonthlySalesDto?> GetMonthlySalesSummary(int year, int month);
}
}

