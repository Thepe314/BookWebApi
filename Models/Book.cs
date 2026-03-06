namespace BookWebApi.Models
{
    public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string? Genre { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; } = 0; // Current stock
    public DateTime PublishedDate { get; set; }
}
}

