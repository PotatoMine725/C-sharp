using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BaitapMVC.Controllers
{
    public class HelloController : Controller
    {
        // GET: Hello
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult TuiLaMVC(string name)
        {
            return Content("Hello " + name + ", Tui là MVC mà!");
        }
        public ActionResult HocMVCKhongKho() {
            ViewBag.ThongDiep = "Hoc MVC khong kho";
            return View();
        }
    }
}