using BookShop.Data;
using BookShop.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Reflection.Metadata;

namespace BookShop.Controllers
{
    public class OrderController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        public OrderController(IUnitOfWork unitOfWork)
        {
            _unitOfWork=unitOfWork;
        }
        [HttpGet]
        public async Task<IActionResult> Order(int id)
        {
            bool isFind = await _unitOfWork.Books.GetBookByIdAsync(id);
            if (!isFind)
            {
                return NotFound();
            }

            var model = new OrderViewModel
            {
                BookId = id,
                Quantity = 1
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Order(CreateOrderViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var stock = await _unitOfWork.Books.GetStockAsync(model.BookId);
                if (stock < 0)
                    return NotFound("Not found book");

                if (stock < model.Quantity)
                    return BadRequest($"Stock Not avaiable! Available: {stock}");

    
                await _unitOfWork.Orders.AddOrderAsync(model.BookId, model.CustomerEmail, model.Quantity);


                await _unitOfWork.Books.DecreaseStockAsync(model.BookId, model.Quantity);


                _unitOfWork.Commit();

                return Content("Order confirmed! Stock updated.");
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback(); // 1 & 2 duitai cancel hoye jabe!
                return StatusCode(500, $"Order failed (Rolled back): {ex.Message}");
            }
        }
    }
}
