using Microsoft.AspNetCore.Mvc;

namespace MvcProjeKampi.Controllers
{
    public class ErrorPageController : Controller
    {
        public IActionResult Page404()
        {
            Response.StatusCode = 404; return View();   
        }
    }
}
