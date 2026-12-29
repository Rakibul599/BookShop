namespace BookShop.Models.ViewModels
{
    public class BookViewModel
    {
        public int Id { get; set; }
        public string? Category { get; set; }
        public string? Title { get; set; }
        public string? Author { get; set; }
        public decimal Price { get; set; }
        public bool InStock { get; set; }
    }
}
