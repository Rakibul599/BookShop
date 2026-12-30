using System.ComponentModel.DataAnnotations;

namespace BookShop.Models.ViewModels
{
    public class CreateBookViewModel
    {
        [Required(ErrorMessage ="Category is required")]
        public string? Category { get; set; }
        [Required(ErrorMessage ="Book Title is Required")]
        [StringLength(100,ErrorMessage ="Title is maximum lenght 100 and minumum length 10",MinimumLength =5)]
        public string? Title { get; set; }
        [Required(ErrorMessage ="Author is Required")]
        public string? Author { get; set; }
        [Range(10,1000,ErrorMessage ="Product Price is 10 to 1000")]
        public decimal Price { get; set; }
        public int Stock {  get; set; }
        public bool InStock { get; set; } = true;
    }
}
