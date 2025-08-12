using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using CMS.Models;
using CMS.Models.View.Projects;
using Microsoft.AspNet.Identity;

namespace CMS.Controllers
{
    public class DocController : BaseController
    {
        private CMSEntities db = new CMSEntities();

        // GET: Profile
        public ActionResult Index(int id)
        {
            var model = db.Docs.Where(x => x.FeatureId == id).ToList();
            ViewBag.Info = db.Features.SingleOrDefault(x => x.FeatureId == id);
            return View(model);
            
        }

        public ActionResult Detail(int id)
        {
            var model = db.Docs.Where(x => x.DocParentId == id).ToList();
            ViewBag.Info = (from f in db.Features
                    join p in db.Docs on f.FeatureId equals p.FeatureId
                     where p.DocId == id
                     select new DocsViewModel()
                     {
                         FeatureId = f.FeatureId,
                         FeatureName = f.Name,
                         DocId = p.DocId,
                         DocName = p.DocName

                     }).SingleOrDefault();
//            ViewBag.Info = db.Profiles.SingleOrDefault(x => x.ProfileId == id);
            return View(model);

        }

        public ActionResult CheckList(int id)
        {
            var model = db.Profiles.Where(x => x.ProfileParentId == id).ToList();
            ViewBag.Info = (from f in db.Features
                join p in db.Profiles on f.FeatureId equals p.FeatureId
                join c in db.Profiles on p.ProfileId equals c.ProfileParentId
                where c.ProfileId == id
                select new ProfilesViewModel()
                {
                    FeatureId = f.FeatureId,
                    FeatureName = f.Name,
                    ProfileId = p.ProfileId,
                    ProfileName = p.ProfileName,
                    ChildId = c.ProfileId,
                    ChildName = c.ProfileName
                }).SingleOrDefault();
            return View(model);

        }

        // GET: Profile/Create
        public ActionResult Create(int id)
        {
            var model = new Doc();
            model.FeatureId = id;
            return View(model);
        }

        // POST: Profile/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
//        [ValidateAntiForgeryToken]
        public ActionResult Create(Doc profile)
        {
            if (ModelState.IsValid)
            {
                var temp = new Doc();
                temp.FeatureId = profile.FeatureId;
                temp.DocParentId = 0;
                temp.DocName = profile.DocName;
                temp.TimeCreated = DateTime.Now;
                temp.UpdatedByUser = User.Identity.GetUserName();
                db.Docs.Add(temp);
                db.SaveChanges();
                return RedirectToAction("Index", "Doc", new { id = profile.FeatureId });
            }

            return View(profile);
        }

//        public ActionResult CreateDetail(int id)
//        {
//            var model = new Profile();
//            model.ProfileId = id;
//            return View(model);
//        }
//
//        // POST: Profile/Create
//        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
//        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public ActionResult CreateDetail(Doc profile)
//        {
//            if (ModelState.IsValid)
//            {
//                var temp = new Doc();
//                temp.FeatureId = 0;
//                temp.DocParentId = profile.DocId;
//                temp.DocName = profile.DocName;
//                temp.TimeCreated = DateTime.Now;
//                temp.UpdatedByUser = User.Identity.GetUserName();
//                db.Docs.Add(temp);
//                db.SaveChanges();
//                return RedirectToAction("Detail", "Doc", new { id = profile.DocId });
//            }
//
//            return View(profile);
//        }

        public ActionResult CreateCheckList(int id)
        {
            var model = new Doc();
            model.DocId = id;
            return View(model);
        }

        // POST: Profile/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateCheckList(Doc profile)
        {
            if (ModelState.IsValid)
            {
                if (profile.Upload != null)
                {
                    var fileName = profile.Upload.FileName;
                    string fileExt = Path.GetExtension(fileName);
                    if (fileExt.ToUpper() != ".PDF")
                    {
                        ModelState.AddModelError("Upload", "Bạn cần tải lên file định dạng PDF!");
                        return View(profile);
                    }
                    string path = Path.Combine(Server.MapPath("~/UploadedFiles"), fileName);
                    string url = Url.Content(Path.Combine("~/UploadedFiles/", fileName));
                    profile.Upload.SaveAs(path);
                    profile.FileUpload = url;
                }
                var temp = new Doc();
                temp.DocUrl = profile.FileUpload;
                temp.FeatureId = 0;
                temp.DocParentId = profile.DocId;
                temp.DocName = profile.DocName;
                temp.TimeCreated = DateTime.Now;
                temp.UpdatedByUser = User.Identity.GetUserName();
                db.Docs.Add(temp);
                db.SaveChanges();
                return RedirectToAction("Detail", "Doc", new { id = profile.DocId });
            }

            return View(profile);
        }

        // GET: Profile/Edit/5
        public ActionResult Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Doc profile = db.Docs.Find(id);
            if (profile == null)
            {
                return HttpNotFound();
            }
            return View(profile);
        }

        // POST: Profile/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Doc profile)
        {
            if (ModelState.IsValid)
            {
                profile.TimeCreated = DateTime.Now;
                profile.UpdatedByUser = User.Identity.GetUserName();
                profile.DocParentId = 0;
                db.Entry(profile).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index", "Doc", new { id = profile.FeatureId });
            }
            return View(profile);
        }

        public ActionResult EditCheckList(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Doc profile = db.Docs.Find(id);
            profile.FileUpload = profile.DocUrl;
            if (profile == null)
            {
                return HttpNotFound();
            }
            return View(profile);
        }

        // POST: Profile/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditCheckList(Doc profile)
        {
            if (ModelState.IsValid)
            {
                if (profile.Upload != null)
                {
                    var fileName = profile.Upload.FileName;
                    string fileExt = Path.GetExtension(fileName);
                    if (fileExt.ToUpper() != ".PDF")
                    {
                        ModelState.AddModelError("Upload", "Bạn cần tải lên file định dạng PDF!");
                        return View(profile);
                    }
                    string path = Path.Combine(Server.MapPath("~/UploadedFiles"), fileName);
                    string url = Url.Content(Path.Combine("~/UploadedFiles/", fileName));
                    profile.Upload.SaveAs(path);
                    profile.FileUpload = url;
                    profile.DocUrl = url;
                }
                profile.DocUrl = profile.FileUpload;
                profile.TimeCreated = DateTime.Now;
                profile.UpdatedByUser = User.Identity.GetUserName();
                profile.DocParentId = profile.DocParentId;
                profile.FeatureId = 0;
                db.Entry(profile).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Detail", "Doc", new { id = profile.DocParentId });
            }
            return View(profile);
        }

        public ActionResult DeleteConfirmed(long id)
        {
            Doc profile = db.Docs.Find(id);
            db.Docs.Remove(profile);
            db.SaveChanges();
            return RedirectToAction("Index", "Doc", new { id = profile.FeatureId });
        }

        public ActionResult DeleteCheckListConfirmed(long id)
        {
            Doc profile = db.Docs.Find(id);
            db.Docs.Remove(profile);
            db.SaveChanges();
            return RedirectToAction("Detail", "Doc", new { id = profile.DocParentId });
        }

        public ActionResult DownloadFile(string filePath)
        {
            string fullName = Server.MapPath(filePath);

            byte[] fileBytes = GetFile(fullName);
            return File(
                fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, filePath);
        }

        byte[] GetFile(string s)
        {
            System.IO.FileStream fs = System.IO.File.OpenRead(s);
            byte[] data = new byte[fs.Length];
            int br = fs.Read(data, 0, data.Length);
            if (br != fs.Length)
                throw new System.IO.IOException(s);
            return data;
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
