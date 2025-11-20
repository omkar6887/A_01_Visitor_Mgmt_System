using A_01_Visitor_Mgmt_System.Models;
using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace A_01_Visitor_Mgmt_System.Controllers
{
    public class DashboardController : Controller
    {
        private VisitorDBEntities1 db = new VisitorDBEntities1(); // unified DB context

        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (Session["UserId"] == null)
            {
                filterContext.Result = RedirectToAction("Login", "Account");
            }
            base.OnActionExecuting(filterContext);
        }

        // GET: Dashboard
        public ActionResult Index()
        {
            DateTime today = DateTime.Today;

            // Total visitors
            ViewBag.TotalVisitors = db.Visits.Count();

            // Today's visitors
            ViewBag.TodayVisitors = db.Visits
                                       .Where(v => DbFunctions.TruncateTime(v.CheckIn) == today)
                                       .Count();

            // Currently inside
            ViewBag.InsideCount = db.Visits
                                     .Where(v => v.Status == "Checked In") // match status from VisitsController
                                     .Count();

            // Checked out today
            ViewBag.CheckedOutToday = db.Visits
                                        .Where(v => DbFunctions.TruncateTime(v.CheckOut) == today)
                                        .Count();

            // Recent 5 visits (include Visitor)
            var recent = db.Visits.Include(v => v.Visitor)
                                  .OrderByDescending(v => v.VisitId)
                                  .Take(5)
                                  .ToList();

            return View(recent);
        }
    }
}
