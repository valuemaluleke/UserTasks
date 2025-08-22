using Microsoft.AspNetCore.Mvc;

namespace UsersTasksApi.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
