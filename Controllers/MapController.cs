using Microsoft.AspNetCore.Mvc;

namespace IntercityCarRental.Controllers
{
    public class MapController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
