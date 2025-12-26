using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using LTW_NHOM8.Models;

namespace LTW_NHOM8.Controllers
{
    public class AdminCategoryGroupsController : Controller
    {
        private DB_LTWEntities db = new DB_LTWEntities();

        // GET: AdminCategoryGroups
        public ActionResult Index()
        {
            return View(db.CategoryGroups.ToList());
        }

        // GET: AdminCategoryGroups/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CategoryGroup categoryGroup = db.CategoryGroups.Find(id);
            if (categoryGroup == null)
            {
                return HttpNotFound();
            }
            return View(categoryGroup);
        }

        // GET: AdminCategoryGroups/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: AdminCategoryGroups/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "GroupId,GroupCode,GroupName,SortOrder,IsActive")] CategoryGroup categoryGroup)
        {
            if (ModelState.IsValid)
            {
                db.CategoryGroups.Add(categoryGroup);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(categoryGroup);
        }

        // GET: AdminCategoryGroups/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CategoryGroup categoryGroup = db.CategoryGroups.Find(id);
            if (categoryGroup == null)
            {
                return HttpNotFound();
            }
            return View(categoryGroup);
        }

        // POST: AdminCategoryGroups/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "GroupId,GroupCode,GroupName,SortOrder,IsActive")] CategoryGroup categoryGroup)
        {
            if (ModelState.IsValid)
            {
                db.Entry(categoryGroup).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(categoryGroup);
        }

        // GET: AdminCategoryGroups/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CategoryGroup categoryGroup = db.CategoryGroups.Find(id);
            if (categoryGroup == null)
            {
                return HttpNotFound();
            }
            return View(categoryGroup);
        }

        // POST: AdminCategoryGroups/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            CategoryGroup categoryGroup = db.CategoryGroups.Find(id);
            db.CategoryGroups.Remove(categoryGroup);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
