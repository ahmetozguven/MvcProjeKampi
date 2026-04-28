using DataAccessLayer.Concrete;
using EntityLayer.Concrete;
using Microsoft.AspNetCore.Mvc;

namespace MvcProjeKampi.Controllers
{
    public class LoginController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
		public IActionResult Index(Admin p)
		{
            //Context context = new Context();    
            //var adminuserinfo=context.Admins.FirstOrDefault(x=>x.AdminUserName == p.AdminUserName 
            //&& x.AdminPassword==p.AdminPassword);
            //if (adminuserinfo!=null)
            //{
            //    return RedirectToAction("Index", "AdminCategory");
            //}
            //else
            //{
            //    return RedirectToAction("Index");
            //}


			return View();
		}
        [HttpGet]
        public ActionResult WriterLogin()
        {
            return View();
        }
        [HttpPost]
        public IActionResult WriterLogin(Writer p) 
        {
            //Context context = new Context();    
            //var adminuserinfo=context.Admins.FirstOrDefault(x=>x.AdminUserName == p.AdminUserName 
            //&& x.AdminPassword==p.AdminPassword);
            //if (adminuserinfo!=null)
            //{
            //    return RedirectToAction("Index", "AdminCategory");
            //}
            //else
            //{
            //    return RedirectToAction("Index");
            //}
            return View();
        }

	}
}
