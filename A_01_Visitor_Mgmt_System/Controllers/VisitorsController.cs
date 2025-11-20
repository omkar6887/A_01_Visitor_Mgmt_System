//using A_01_Visitor_Mgmt_System.Models;
//using System.Linq;
//using System.Web.Mvc;

//public class VisitsController : Controller
//{
//    private VisitorDBEntities1 db = new VisitorDBEntities1();

//    // GET: Visits/Create
//    public ActionResult Create()
//    {
//        ViewBag.VisitorId = new SelectList(db.Visitors.ToList(), "VisitorId", "FullName");
//        return View();
//    }

//    // POST: Visits/Create
//    [HttpPost]
//    [ValidateAntiForgeryToken]
//    public ActionResult Create([Bind(Include = "VisitId,VisitorId,CheckIn,CheckOut,Status")] Visit visit)
//    {
//        if (ModelState.IsValid)
//        {
//            db.Visits.Add(visit);
//            db.SaveChanges();
//            return RedirectToAction("Index");
//        }

//        // Repopulate dropdown if ModelState is invalid
//        ViewBag.VisitorId = new SelectList(db.Visitors.ToList(), "VisitorId", "FullName", visit.VisitorId);
//        return View(visit);
//    }

//    // GET: Visits/Edit/5
//    public ActionResult Edit(int? id)
//    {
//        if (id == null)
//            return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);

//        var visit = db.Visits.Find(id);
//        if (visit == null)
//            return HttpNotFound();

//        ViewBag.VisitorId = new SelectList(db.Visitors.ToList(), "VisitorId", "FullName", visit.VisitorId);
//        return View(visit);
//    }

//    // POST: Visits/Edit/5
//    [HttpPost]
//    [ValidateAntiForgeryToken]
//    public ActionResult Edit([Bind(Include = "VisitId,VisitorId,CheckIn,CheckOut,Status")] Visit visit)
//    {
//        if (ModelState.IsValid)
//        {
//            db.Entry(visit).State = System.Data.Entity.EntityState.Modified;
//            db.SaveChanges();
//            return RedirectToAction("Index");
//        }

//        ViewBag.VisitorId = new SelectList(db.Visitors.ToList(), "VisitorId", "FullName", visit.VisitorId);
//        return View(visit);
//    }
//}


using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using A_01_Visitor_Mgmt_System.Models;

namespace A_01_Visitor_Mgmt_System.Controllers
{
    public class VisitorsController : Controller
    {
        private VisitorDBEntities1 db = new VisitorDBEntities1();

        // GET: Visitors
        public ActionResult Index()
        {
            var visitors = db.Visitors.ToList();
            return View(visitors);
        }

        // GET: Visitors/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Visitor visitor = db.Visitors.Find(id);
            if (visitor == null)
                return HttpNotFound();

            return View(visitor);
        }

        // GET: Visitors/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Visitors/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "VisitorId,FullName,Mobile,Email,Address,Purpose,IdProof,CreatedDate")] Visitor visitor)
        {
            if (ModelState.IsValid)
            {
                visitor.CreatedDate = DateTime.Now; // automatically set CreatedDate
                db.Visitors.Add(visitor);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(visitor);
        }

        // GET: Visitors/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Visitor visitor = db.Visitors.Find(id);
            if (visitor == null)
                return HttpNotFound();

            return View(visitor);
        }

        // POST: Visitors/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "VisitorId,FullName,Mobile,Email,Address,Purpose,IdProof,CreatedDate")] Visitor visitor)
        {
            if (ModelState.IsValid)
            {
                db.Entry(visitor).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(visitor);
        }

        // GET: Visitors/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Visitor visitor = db.Visitors.Find(id);
            if (visitor == null)
                return HttpNotFound();

            return View(visitor);
        }

        // POST: Visitors/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Visitor visitor = db.Visitors.Find(id);
            db.Visitors.Remove(visitor);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();
            base.Dispose(disposing);
        }
    }
}
