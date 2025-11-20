//using A_01_Visitor_Mgmt_System.Models;
//using System;
//using System.Collections.Generic;
//using System.Data.Entity;
//using System.Linq;
//using System.Web;
//using System.Web.Mvc;

//namespace A_01_Visitor_Mgmt_System.Controllers
//{
//    public class HomeController : Controller
//    {
//        private VisitorDBEntities1 db = new VisitorDBEntities1();
//        //public ActionResult Dashboard()
//        //{
//        //    var today = DateTime.Today;

//        //    var totalVisitors = db.Visitors.Count();
//        //    var todaysVisits = db.Visits.Where(v => v.CheckIn >= today).Count();
//        //    var currentlyInside = db.Visits.Where(v => v.CheckOut == null).Count();
//        //    var totalEmployees = db.Employees.Count();

//        //    var todaysList = db.Visits
//        //                       .Where(v => v.CheckIn >= today)
//        //                       .ToList();

//        //    ViewBag.TotalVisitors = totalVisitors;
//        //    ViewBag.TodaysVisits = todaysVisits;
//        //    ViewBag.CurrentlyInside = currentlyInside;
//        //    ViewBag.TotalEmployees = totalEmployees;


//        //    var last7Days = DateTime.Today.AddDays(-6);

//        //    var chartData = db.Visits
//        //        .Where(v => v.CheckIn >= last7Days)
//        //        .GroupBy(v => v.CheckIn.Value.Date)
//        //        .Select(g => new
//        //        {
//        //            Date = g.Key.ToString("dd MMM"),
//        //            Count = g.Count()
//        //        }).ToList();

//        //    ViewBag.ChartLabels = chartData.Select(x => x.Date).ToArray();
//        //    ViewBag.ChartValues = chartData.Select(x => x.Count).ToArray();


//        //    return View(todaysList);

//        // Today's Visits
//        //var today = DateTime.Today;
//        //int visitsToday = db.Visits.Count(v => DbFunctions.TruncateTime(v.CheckIn) == today);

//        //// Currently Inside
//        //int currentlyInside = db.Visits.Count(v => v.Status == "Checked In");

//        //// Total Visitors
//        //int totalVisitors = db.Visits.Count();

//        //// Recent Visitors (last 5)
//        //var recentVisitors = db.Visits.OrderByDescending(v => v.CheckIn).Take(5).ToList();

//        //// Prepare data for chart (example: visits per day for last 7 days)
//        //var chartData = new List<int>();
//        //var chartLabels = new List<string>();
//        //for (int i = 6; i >= 0; i--)
//        //{
//        //    var date = today.AddDays(-i);
//        //    chartLabels.Add(date.ToString("dd/MM"));
//        //    chartData.Add(db.Visits.Count(v => DbFunctions.TruncateTime(v.CheckIn) == date));
//        //}

//        //ViewBag.VisitsToday = visitsToday;
//        //ViewBag.CurrentlyInside = currentlyInside;
//        //ViewBag.TotalVisitors = totalVisitors;
//        //ViewBag.RecentVisitors = recentVisitors;
//        //ViewBag.ChartLabels = chartLabels;
//        //ViewBag.ChartData = chartData;

//        //return View();


//        //}


//        public ActionResult Dashboard()
//        {
//            var visits = db.Visits
//                           .OrderByDescending(v => v.CheckIn)
//                           .Take(10) // or all if you want
//                           .ToList();

//            // ViewBag stats
//            ViewBag.TotalVisitors = db.Visitors.Count();
//            ViewBag.VisitsToday = db.Visits.Count(v => DbFunctions.TruncateTime(v.CheckIn) == DateTime.Today);
//            ViewBag.CurrentlyInside = db.Visits.Count(v => v.Status == "Checked In");
//            ViewBag.TotalEmployees = db.Employees.Count();

//            // Chart data
//            var chartLabels = new List<string>();
//            var chartData = new List<int>();
//            var today = DateTime.Today;
//            for (int i = 6; i >= 0; i--)
//            {
//                var date = today.AddDays(-i);
//                chartLabels.Add(date.ToString("dd/MM"));
//                chartData.Add(db.Visits.Count(v => DbFunctions.TruncateTime(v.CheckIn) == date));
//            }
//            ViewBag.ChartLabels = chartLabels;
//            ViewBag.ChartData = chartData;

//            return View(visits); // <--- pass the model here
//        }


//    }
//}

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
            // Get last 10 visits for recent list
            var visits = db.Visits
                           .Include(v => v.Visitor)
                           .OrderByDescending(v => v.CheckIn)
                           .Take(10)
                           .ToList();

            // ViewBag stats
            ViewBag.TotalVisitors = db.Visitors.Count();
            ViewBag.VisitsToday = db.Visits.Count(v => v.CheckIn != null && DbFunctions.TruncateTime(v.CheckIn) == DbFunctions.TruncateTime(DateTime.Now));
            ViewBag.CurrentlyInside = db.Visits.Count(v => v.Status == "Checked In");
            ViewBag.TotalEmployees = db.Employees.Count();

            // Chart for last 7 days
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
