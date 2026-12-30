namespace BookShop.Models.ViewModels
{
    public class OrderViewModel
    {
        public int BookId { get; set; }
        public string? CustomerEmail { get; set; }
        public int Quantity { get; set; }
    }
}
