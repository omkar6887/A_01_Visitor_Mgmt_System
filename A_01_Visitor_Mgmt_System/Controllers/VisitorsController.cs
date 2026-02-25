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

    
        public ActionResult Index()
        {
            var visitors = db.Visitors.ToList();
            return View(visitors);
        }

        
        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Visitor visitor = db.Visitors.Find(id);
            if (visitor == null)
                return HttpNotFound();

            return View(visitor);
        }

        
        public ActionResult Create()
        {
            return View();
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "VisitorId,FullName,Mobile,Email,Address,Purpose,IdProof,CreatedDate")] Visitor visitor)
        {
            if (ModelState.IsValid)
            {
                visitor.CreatedDate = DateTime.Now; 
                db.Visitors.Add(visitor);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(visitor);
        }

       
        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Visitor visitor = db.Visitors.Find(id);
            if (visitor == null)
                return HttpNotFound();

            return View(visitor);
        }

        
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

        
        public ActionResult Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Visitor visitor = db.Visitors.Find(id);
            if (visitor == null)
                return HttpNotFound();

            return View(visitor);
        }

        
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
