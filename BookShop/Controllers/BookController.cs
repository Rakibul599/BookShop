using BookShop.Filters;
using BookShop.Models;
using BookShop.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
namespace BookShop.Controllers
{
    [LogActionFilter]
    public class BookController : Controller
    {
        private readonly AppSettings _appSettings;
        public BookController(IOptions<AppSettings> options)
        {
            _appSettings = options.Value;
        }
        private static readonly List<BookViewModel> _books = new()
        {
            new() { Id = 1, Category="Programming", Title = "ASP.NET Core in Action", Author = "Andrew Lock", Price = 850, InStock = true },
            new() { Id = 2, Category="Programming", Title = "Clean Code", Author = "Robert Martin", Price = 650, InStock = false },
            new() { Id = 3  ,Category="Programming", Title = "SQL Server Internals", Author = "Kalen Delaney", Price = 950, InStock = true },
             new() { Id = 3  ,Category="Database", Title = "SQL Server Internals", Author = "Kalen Delaney", Price = 950, InStock = true }
        };
        [HttpGet("")]
        [HttpGet("book")]
        public IActionResult Index(string? Category)
        {

            if (Category != null)
            {
                var book=_books.Where(b=>b.Category==Category).ToList();
                return View(book);
            }
            //books.Add("C# basic");
            //books.Add("Asp dot net core");
            ViewBag.SiteName = _appSettings.SiteName;
            ViewBag.DiscountEnabled = _appSettings.EnableDiscount;
            return View(_books);
            //return Content("All books Page..");
        }
        public IActionResult Details(int id)
        {
            if(id<=0)
            {
                return BadRequest("Invalid book Request");
            }
            var book = _books.FirstOrDefault(b=>b.Id==id);
            if (book == null)
            {
                return NotFound();
            }
            //return Content($"Book Id is {id}");
            return View(book);
        }
        [HttpGet("Create")]
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost("Create")]
        [Authorize(Roles = "Admin")]
        public IActionResult Create(CreateBookViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            if(_books.Any(b=>b.Title.Equals(model.Title,StringComparison.OrdinalIgnoreCase)))
            {
                ModelState.AddModelError("Title", "This Title Already available");
                return View(model);
            }
            var newId=_books.Count==0?1:_books.Max(b=>b.Id)+1;
            _books.Add(new BookViewModel
            {
                Id = newId,
                Title = model.Title,
                Author = model.Author,
                Category = model.Category,
                Price = model.Price,
                InStock = model.InStock
            });

            return RedirectToAction(nameof(Index));
        }
    }
}
