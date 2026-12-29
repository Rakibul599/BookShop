namespace BookShop.Models
{
    public class AppSettings
    {
        public string? SiteName { get; set; } 
        public int MaxBooksPerPage { get; set; }
        public bool EnableDiscount { get; set; }
    }
}
