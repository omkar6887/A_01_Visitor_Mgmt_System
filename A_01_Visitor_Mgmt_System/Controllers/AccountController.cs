using A_01_Visitor_Mgmt_System.Models;
using System;
using System.Linq;
using System.Web.Mvc;

namespace A_01_Visitor_Mgmt_System.Controllers
{
    public class AccountController : Controller
    {
        private VisitorDBEntities2 db = new VisitorDBEntities2(); 
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(string email, string password)
        {
            var user = db.Users.FirstOrDefault(u => u.Email == email && u.Password == password);
            if (user != null)
            {
                
                Session["UserId"] = user.UserId;
                Session["UserName"] = user.FullName; 
                Session["UserRole"] = user.Role;

                if (user.Role == "Admin")
                    return RedirectToAction("Dashboard", "Home");
                else
                    return RedirectToAction("Index", "Visits"); 
            }

            ViewBag.Error = "Invalid credentials";
            return View();
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
