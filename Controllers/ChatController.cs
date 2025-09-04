using Microsoft.AspNetCore.Mvc;

namespace QuickChat.Controllers
{
    public class ChatController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
