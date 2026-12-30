using BookShop.Data;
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
        private readonly IUnitOfWork _unitOfWork;
        public BookController(IUnitOfWork uow,IOptions<AppSettings> options)
        {
            _appSettings = options.Value;
            _unitOfWork = uow;
        }
        // private static readonly List<BookViewModel> _books = new()
        // {
        //     new() { Id = 1, Category="Programming", Title = "ASP.NET Core in Action", Author = "Andrew Lock", Price = 850, InStock = true },
        //     new() { Id = 2, Category="Programming", Title = "Clean Code", Author = "Robert Martin", Price = 650, InStock = false },
        //     new() { Id = 3  ,Category="Programming", Title = "SQL Server Internals", Author = "Kalen Delaney", Price = 950, InStock = true },
        //      new() { Id = 3  ,Category="Database", Title = "SQL Server Internals", Author = "Kalen Delaney", Price = 950, InStock = true }
        // };
        [HttpGet("")]
        [HttpGet("book")]
        public async Task<IActionResult> Index(string? Category)
        {
            var books=await _unitOfWork.Books.GetAllAsync();

            if (Category != null)
            {
                var book=books.Where(b=>b.Category==Category).ToList();
                return View(book);
            }
            //books.Add("C# basic");
            //books.Add("Asp dot net core");
            ViewBag.SiteName = _appSettings.SiteName;
            ViewBag.DiscountEnabled = _appSettings.EnableDiscount;
            
            return View(books);
            //return Content("All books Page..");
        }
        public async Task<IActionResult> Details(int id)
        {
            if(id<=0)
            {
                return BadRequest("Invalid book Request");
            }
            var books=await _unitOfWork.Books.DetailsBookAsync(id);
            if (books == null)
            {
                return NotFound();
            }
            //return Content($"Book Id is {id}");
            return View(books);
        }
        [HttpGet("Create")]
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost("Create")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(CreateBookViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            try
            {
                await _unitOfWork.Books.AddAsync(model, stock: 5);
                _unitOfWork.Commit();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                _unitOfWork.Rollback();
                ModelState.AddModelError("", "An error occuered for book save");
                return View(model);
            }
        }
    }
}
