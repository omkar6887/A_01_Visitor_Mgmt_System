using A_01_Visitor_Mgmt_System.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace A_01_Visitor_Mgmt_System.Controllers
{
    public class HomeController : Controller
    {
        private VisitorDBEntities1 db = new VisitorDBEntities1();

        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (Session["UserId"] == null)
            {
                filterContext.Result = RedirectToAction("Login", "Account");
            }
            base.OnActionExecuting(filterContext);
        }

        public ActionResult Dashboard()
        {
            
            var visits = db.Visits
                           .Include(v => v.Visitor)
                           .OrderByDescending(v => v.CheckIn)
                           .Take(10)
                           .ToList();

            
            ViewBag.TotalVisitors = db.Visitors.Count();
            ViewBag.VisitsToday = db.Visits.Count(v => v.CheckIn != null && DbFunctions.TruncateTime(v.CheckIn) == DbFunctions.TruncateTime(DateTime.Now));
            ViewBag.CurrentlyInside = db.Visits.Count(v => v.Status == "Checked In");
            ViewBag.TotalEmployees = db.Employees.Count();

            
            var chartLabels = new List<string>();
            var chartData = new List<int>();
            var today = DateTime.Today;
            for (int i = 6; i >= 0; i--)
            {
                var date = today.AddDays(-i);
                chartLabels.Add(date.ToString("dd/MM"));
                chartData.Add(db.Visits.Count(v => v.CheckIn != null && DbFunctions.TruncateTime(v.CheckIn) == date));
            }
            ViewBag.ChartLabels = chartLabels;
            ViewBag.ChartData = chartData;

            return View(visits);
        }
    }
}
