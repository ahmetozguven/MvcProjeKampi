using BusinessLayer.Concrete;
using DataAccessLayer.Abstract;
using DataAccessLayer.EntityFramework;
using Microsoft.AspNetCore.Mvc;

namespace MvcProjeKampi.Controllers
{
	public class DefaultController : Controller
	{
		HeadingManager hm= new HeadingManager(new EfHeadingDal());
		ContentManager cm= new ContentManager(new EfContentDal());
        public ActionResult Headings()
        {
            var headinglist = hm.GetList();
            return View(headinglist);
        }
        public PartialViewResult Index()
		{
			var contentlist = cm.GetList();
			return PartialView(contentlist);
		}
		
	}
}
