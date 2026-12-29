using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BookShop.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult Login(string returnUrl=null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(string? username, string password,string? returnUrl=null)
        {
            string? role=null;
            if(username=="admin" && password=="1234")
            {
                role = "Admin";
            }
            else if(username=="user" && password=="1234")
            {
                role = "Customer";
            }
            if (role == null) {
                ViewBag.Error = "UserName or Password Invalied";
             return View();
            }
            //User identity info
            var claims = new List<Claim> { 
                new(ClaimTypes.Name,username),
                new(ClaimTypes.Role,role)
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal=new ClaimsPrincipal(identity);

            //set browser encripted cookie
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Book");

        }
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Book");
        }

        [HttpGet]
        public IActionResult AccessDenied() => View();
    }
}
