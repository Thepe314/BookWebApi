namespace BookWebApi.Models
{
    public class BookResponseDto
    {
        public int Id { get; set; }  // Include Id for responses
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string? Genre { get; set; }
        public int Stock { get; set; } = 0;
        public decimal Price { get; set; }
        public DateTime? PublishedDate { get; set; }
    }
}