using Microsoft.AspNetCore.Mvc;

namespace FeedbackApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            if (User.IsInRole("Admin"))
                return RedirectToAction("Index", "Survey");
            return View();
        }
    }
}
