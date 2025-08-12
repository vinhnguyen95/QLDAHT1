using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using CMS.Models;
using Microsoft.AspNet.Identity;

namespace CMS.Controllers
{
    public class TestProjectController : Controller
    {
        private CMSEntities db = new CMSEntities();

        // GET: TestProject
        public ActionResult Index()
        {
//            var listId = db.Projects.Where(x=>x.ProjectId > 26).ToList();
//            
//            foreach (var item in listId)
//            {
//                var listDetailProject = db.Contents.Where(x => x.ParentId == 1).OrderBy(x => x.DisplayOrder).ToList().Select(x => new DetailProject()
//                {
//                    DetailProjectUrl = x.Code,
//                    DetailProjectName = x.Name,
//                    ProjectId = item.ProjectId,
//                    TimeCreated = DateTime.Now,
//                    UpdatedByUser = User.Identity.GetUserName()
//                });
//                db.DetailProjects.AddRange(listDetailProject);
//                db.SaveChanges();
//            }
//            var listDetailProject = db.Contents.Where(x => x.ParentId == 1).OrderBy(x => x.DisplayOrder).ToList().Select(x => new DetailProject()
//            {
//                DetailProjectUrl = x.Code,
//                DetailProjectName = x.Name,
//                ProjectId = tempProject.ProjectId,
//                TimeCreated = DateTime.Now,
//                UpdatedByUser = User.Identity.GetUserName()
//            });

           
            return View(db.Projects.ToList());
        }

        // GET: TestProject/Details/5
        public ActionResult Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Project project = db.Projects.Find(id);
            if (project == null)
            {
                return HttpNotFound();
            }
            return View(project);
        }

        // GET: TestProject/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: TestProject/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ProjectName,TimeCreated,UpdatedByUser,ProjectId,FeatureId")] Project project)
        {
            if (ModelState.IsValid)
            {
                db.Projects.Add(project);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(project);
        }

        // GET: TestProject/Edit/5
        public ActionResult Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Project project = db.Projects.Find(id);
            if (project == null)
            {
                return HttpNotFound();
            }
            return View(project);
        }

        // POST: TestProject/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ProjectName,TimeCreated,UpdatedByUser,ProjectId,FeatureId")] Project project)
        {
            if (ModelState.IsValid)
            {
                db.Entry(project).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(project);
        }

        // GET: TestProject/Delete/5
        public ActionResult Delete(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Project project = db.Projects.Find(id);
            if (project == null)
            {
                return HttpNotFound();
            }
            return View(project);
        }

        // POST: TestProject/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(long id)
        {
            Project project = db.Projects.Find(id);
            db.Projects.Remove(project);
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
