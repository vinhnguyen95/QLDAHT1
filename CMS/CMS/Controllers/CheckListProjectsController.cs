using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using CMS.Models;

namespace CMS.Controllers
{
    public class CheckListProjectsController : Controller
    {
        private CMSEntities db = new CMSEntities();

        // GET: CheckListProjects
        public ActionResult Index()
        {
            return View(db.CheckListProjects.ToList());
        }

        // GET: CheckListProjects/Details/5
        public ActionResult Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CheckListProject checkListProject = db.CheckListProjects.Find(id);
            if (checkListProject == null)
            {
                return HttpNotFound();
            }
            return View(checkListProject);
        }

        // GET: CheckListProjects/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: CheckListProjects/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "CheckListProjectId,CheckListProjectName,TimeCreated,UpdatedByUser,CheckListProjectUrl,SubDetailProjectId,CheckListCode,CheckListLevel,CheckListSigner,CheckListDocType,CheckListType,CheckListNote")] CheckListProject checkListProject)
        {
            if (ModelState.IsValid)
            {
                db.CheckListProjects.Add(checkListProject);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(checkListProject);
        }

        // GET: CheckListProjects/Edit/5
        public ActionResult Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CheckListProject checkListProject = db.CheckListProjects.Find(id);
            if (checkListProject == null)
            {
                return HttpNotFound();
            }
            return View(checkListProject);
        }

        // POST: CheckListProjects/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "CheckListProjectId,CheckListProjectName,TimeCreated,UpdatedByUser,CheckListProjectUrl,SubDetailProjectId,CheckListCode,CheckListLevel,CheckListSigner,CheckListDocType,CheckListType,CheckListNote")] CheckListProject checkListProject)
        {
            if (ModelState.IsValid)
            {
                db.Entry(checkListProject).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(checkListProject);
        }

        // GET: CheckListProjects/Delete/5
        public ActionResult Delete(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CheckListProject checkListProject = db.CheckListProjects.Find(id);
            if (checkListProject == null)
            {
                return HttpNotFound();
            }
            return View(checkListProject);
        }

        // POST: CheckListProjects/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(long id)
        {
            CheckListProject checkListProject = db.CheckListProjects.Find(id);
            db.CheckListProjects.Remove(checkListProject);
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
