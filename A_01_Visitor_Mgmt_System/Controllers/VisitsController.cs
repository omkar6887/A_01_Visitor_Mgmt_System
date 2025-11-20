using A_01_Visitor_Mgmt_System.Models;
using System;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;
using System.Web.Mvc;

namespace A_01_Visitor_Mgmt_System.Controllers
{
    public class VisitsController : Controller
    {
        private VisitorDBEntities1 db = new VisitorDBEntities1();

        // Session check for all actions
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (Session["UserId"] == null)
            {
                filterContext.Result = RedirectToAction("Login", "Account");
            }
            base.OnActionExecuting(filterContext);
        }

        // GET: Visits
        public ActionResult Index(string search, DateTime? fromDate, DateTime? toDate, string status, int? employeeId)
        {
            var visits = db.Visits.Include(v => v.Visitor).Include(v => v.Employee).AsQueryable();

            if (!string.IsNullOrEmpty(search))
                visits = visits.Where(v => v.Visitor.FullName.Contains(search));

            if (fromDate != null)
                visits = visits.Where(v => v.CheckIn >= fromDate);

            if (toDate != null)
            {
                DateTime finalDate = toDate.Value.AddDays(1).AddSeconds(-1);
                visits = visits.Where(v => v.CheckIn <= finalDate);
            }

            if (!string.IsNullOrEmpty(status))
                visits = visits.Where(v => v.Status == status);

            if (employeeId != null)
                visits = visits.Where(v => v.EmployeeId == employeeId);

            ViewBag.EmployeeList = new SelectList(db.Employees, "EmployeeId", "EmployeeName");

            return View(visits.OrderByDescending(v => v.CheckIn).ToList());
        }

        // GET: Visits/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Visit visit = db.Visits.Find(id);
            if (visit == null) return HttpNotFound();

            return View(visit);
        }

        // GET: Visits/Create
        public ActionResult Create()
        {
            ViewBag.EmployeeId = new SelectList(db.Employees, "EmployeeId", "EmployeeName");
            ViewBag.VisitorId = new SelectList(db.Visitors, "VisitorId", "FullName");
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Visit visit, HttpPostedFileBase PhotoFile)
        {
            if (ModelState.IsValid)
            {
                // Set CheckIn time and status
                visit.CheckIn = DateTime.Now;
                visit.Status = "Checked In";

                // Handle photo upload or use default Visitor1.jpg
                if (PhotoFile != null && PhotoFile.ContentLength > 0)
                {
                    string uploadDir = Server.MapPath("~/Images");

                    if (!Directory.Exists(uploadDir))
                    {
                        Directory.CreateDirectory(uploadDir);
                    }

                    string fileName = Guid.NewGuid() + Path.GetExtension(PhotoFile.FileName);
                    string path = Path.Combine(uploadDir, fileName);
                    PhotoFile.SaveAs(path);

                    visit.Photo = "~/Images/" + fileName;
                }
                else
                {
                    // If no file uploaded, use default Visitor1.jpg
                    visit.Photo = "~/Images/Visitor1.jpg";
                }

                // Add visit to database
                db.Visits.Add(visit);
                db.SaveChanges();

                // Send Email to Employee
                var employee = db.Employees.Find(visit.EmployeeId);
                var visitor = db.Visitors.Find(visit.VisitorId);

                if (employee != null && visitor != null)
                {
                    string subject = "New Visitor Arrival";
                    string body = $"Hello {employee.EmployeeName},<br/>" +
                                  $"Visitor <b>{visitor.FullName}</b> has arrived at {visit.CheckIn}.<br/>" +
                                  $"Purpose: {visitor.Purpose}";

                    SendEmail(employee.Mobile, subject, body);
                }

                return RedirectToAction("Index");
            }

            // Reload dropdowns if model state invalid
            ViewBag.EmployeeId = new SelectList(db.Employees, "EmployeeId", "EmployeeName", visit.EmployeeId);
            ViewBag.VisitorId = new SelectList(db.Visitors, "VisitorId", "FullName", visit.VisitorId);
            return View(visit);
        }



        private void SendEmail(string toEmail, string subject, string body)
        {
            try
            {
                SmtpClient client = new SmtpClient();
                client.Host = System.Configuration.ConfigurationManager.AppSettings["SMTP_Host"];
                client.Port = int.Parse(System.Configuration.ConfigurationManager.AppSettings["SMTP_Port"]);
                client.EnableSsl = true;
                client.Credentials = new NetworkCredential(
                    System.Configuration.ConfigurationManager.AppSettings["SMTP_Email"],
                    System.Configuration.ConfigurationManager.AppSettings["SMTP_Password"]
                );

                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(System.Configuration.ConfigurationManager.AppSettings["SMTP_Email"]);
                mail.To.Add(toEmail);
                mail.Subject = subject;
                mail.Body = body;
                mail.IsBodyHtml = true;

                client.Send(mail);
            }
            catch (Exception ex)
            {
                // Optional: log the exception or ignore it
                System.Diagnostics.Debug.WriteLine("Email sending failed: " + ex.Message);
            }
        }


        // GET: Visits/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Visit visit = db.Visits.Find(id);
            if (visit == null) return HttpNotFound();

            ViewBag.EmployeeId = new SelectList(db.Employees, "EmployeeId", "EmployeeName", visit.EmployeeId);
            ViewBag.VisitorId = new SelectList(db.Visitors, "VisitorId", "FullName", visit.VisitorId);
            return View(visit);
        }

        // POST: Visits/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "VisitId,VisitorId,EmployeeId,InTime,OutTime,Remarks,CheckIn,CheckOut,Status,Photo")] Visit visit)
        {
            if (ModelState.IsValid)
            {
                db.Entry(visit).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.EmployeeId = new SelectList(db.Employees, "EmployeeId", "EmployeeName", visit.EmployeeId);
            ViewBag.VisitorId = new SelectList(db.Visitors, "VisitorId", "FullName", visit.VisitorId);
            return View(visit);
        }

        // GET: Visits/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Visit visit = db.Visits.Find(id);
            if (visit == null) return HttpNotFound();

            return View(visit);
        }

        // POST: Visits/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Visit visit = db.Visits.Find(id);
            db.Visits.Remove(visit);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        // Check-Out
        public ActionResult CheckOut(int id)
        {
            var visit = db.Visits.Find(id);
            if (visit != null)
            {
                visit.CheckOut = DateTime.Now;
                visit.Status = "Checked Out";
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
