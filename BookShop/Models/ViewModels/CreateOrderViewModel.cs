using System.ComponentModel.DataAnnotations;

namespace BookShop.Models.ViewModels
{
    public class CreateOrderViewModel
    {

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Book ID")]
        public int BookId { get; set; }
        [EmailAddress(ErrorMessage ="Valied Email Address Required")]
        public string? CustomerEmail { get; set; }
        [Range(1,10,ErrorMessage ="Product minimum order quantity 1")]
        public int Quantity { get; set; }
    }
}
