using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Models
{
    public class DemoController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Me(int? id)
        {
            return View(id);
        }
    }
}
