using Microsoft.AspNetCore.Mvc;

namespace BankPaymentAPI.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
