using Microsoft.AspNetCore.Mvc;
using BookWebApi.Models;
using BookWebApi.Repository;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Formats.Asn1;

namespace BookApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IBookRepository _repository;

    public BooksController(IBookRepository repository)
    {
        _repository = repository;
    }


    //Get All Books
    [HttpGet]
    public async Task<IActionResult> GetAllBooks()
    {
        var books = await _repository.GetAllBooks();
        //We are getting a list of books so it converts it into list
        var response= books.Select(b =>new BookResponseDto
        {
            Id = b.Id,
            Title = b.Title,
            Author = b.Author,
            Genre = b.Genre,
            Price = b.Price,
            Stock = b.Stock,
            PublishedDate = b.PublishedDate

        });

        return Ok(response);
    }
    
    //Get book by Id
    [HttpGet("{id:int}")]
    public async Task<IActionResult>GetById(int id)
    {
        var book = await _repository.GetBookById(id);
        if(book == null )
        {
              return NotFound();
        }
        var response = new BookResponseDto
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            Genre = book.Genre,
            Price = book.Price,
            Stock = book.Stock,
            PublishedDate = book.PublishedDate
        };
        
        return Ok(response);

    }

    //Create New Book
    [HttpPost]
    public async Task<IActionResult> CreateBook(BookCreateDto dto)
    {
         var book = new Book
         {
            Title = dto.Title,
            Author = dto.Author,
            Genre = dto.Genre,
            Price = dto.Price,
            Stock = dto.Stock,
            PublishedDate = dto.PublishedDate ?? DateTime.UtcNow

         };

         var id = await _repository.CreateBook(book);
         book.Id = id;

         var response = new BookResponseDto
         {
            Title = book.Title,
            Author = book.Author,
            Genre = book.Genre,
            Price = book.Price,
            Stock = book.Stock,
            PublishedDate = book.PublishedDate
         };

         return Ok(new { Message = "Book Created Successfully", Book = response });
    }
  
    //Update the Book by id
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateBook(int id, BookUpdateDto dto)
    {
        var existing = await _repository.GetBookById(id);
        if(existing == null)
        {
            return NotFound("No Book found by the id ");
        }

        existing.Title = dto.Title;
        existing.Author = dto.Author;
        existing.Genre = dto.Genre;
        existing.Price = dto.Price;
        existing.Stock = dto.Stock;
        existing.PublishedDate = dto.PublishedDate ?? existing.PublishedDate;

        var updated = await _repository.UpdateBook(existing);
        if(!updated)
        {
            return NotFound();
        }

        return NoContent();
    }

    //Delete the Book by id
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteBook( int id)
    {
        var deleted = await _repository.DeleteBook(id);
        if(!deleted)
        {
            NotFound();
        }
        return NoContent();
    }

    //Search Books by Genre and Author
    [HttpGet("search")]
    public async Task<IActionResult> SearchByGenreAndAuthor(string? genre,string? author)
    {
        var books = await _repository.SearchBookByGenreAndAuthor(genre,author);

        var response = books.Select(b => new BookResponseDto
        {
            Id = b.Id,
            Title = b.Title,
            Author = b.Author,
            Genre = b.Genre,
            Price = b.Price,
            Stock = b.Stock,
            PublishedDate = b.PublishedDate
        });

        return Ok(response);
    }
     //Buy the stock of a particular book
      [HttpPost("buy")]
        public async Task<IActionResult> BuyBook(BookBuyDto dto)
        {
            await _repository.BuyBook(dto.BookId, dto.Quantity);
            return Ok(new { Message = "Stock updated successfully." });
        }

        // //Sell book
        // [HttpPost("sell")]
        // public async Task<IActionResult> SellBook(BookSellDto dto)
        // {
        //     try
        //     {
        //         var saleId = await _repository.SellBook(dto.BookId, dto.Quantity);
        //         return Ok(new { SaleId = saleId });
        //     }
        //     catch (InvalidOperationException ex)
        //     {
        //         return BadRequest(new { Error = ex.Message });
        //     }
        // }
        // // Monthly Sales Summary
        // [HttpGet("sales-summary")]
        // public async Task<IActionResult> GetMonthlySummary(int year, int month)
        // {
        //     var summary = await _repository.GetMonthlySalesSummary(year, month);

        //     if (summary == null)
        //         return NotFound();

        //     return Ok(summary);
        // }
}