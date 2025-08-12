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
    public class ProfileController : BaseController
    {
        private CMSEntities db = new CMSEntities();

        // GET: Profile
        public ActionResult Index(int id)
        {
            var model = db.Profiles.Where(x => x.FeatureId == id).ToList();
            ViewBag.Info = db.Features.SingleOrDefault(x => x.FeatureId == id);
            return View(model);
            
        }

        public ActionResult Detail(int id)
        {
            var model = db.Profiles.Where(x => x.ProfileParentId == id).ToList();
            ViewBag.Info = (from f in db.Features
                    join p in db.Profiles on f.FeatureId equals p.FeatureId
                     where p.ProfileId == id
                     select new ProfilesViewModel()
                     {
                         FeatureId = f.FeatureId,
                         FeatureName = f.Name,
                         ProfileId = p.ProfileId,
                         ProfileName = p.ProfileName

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
                    ChildName = c.ProfileName,
                    UpdatedByUser = c.UpdatedByUser
                }).SingleOrDefault();
            return View(model);

        }

        // GET: Profile/Create
        public ActionResult Create(int id)
        {
            var model = new Profile();
            model.FeatureId = id;
            return View(model);
        }

        // POST: Profile/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Profile profile)
        {
            if (ModelState.IsValid)
            {
                var temp = new Profile();
                temp.FeatureId = profile.FeatureId;
                temp.ProfileParentId = 0;
                temp.ProfileName = profile.ProfileName;
                temp.TimeCreated = DateTime.Now;
                temp.UpdatedByUser = User.Identity.GetUserName();
                db.Profiles.Add(temp);
                db.SaveChanges();
                return RedirectToAction("Index", "Profile", new { id = profile.FeatureId });
            }

            return View(profile);
        }

        public ActionResult CreateDetail(int id)
        {
            var model = new Profile();
            model.ProfileId = id;
            return View(model);
        }

        // POST: Profile/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateDetail(Profile profile)
        {
            if (ModelState.IsValid)
            {
                var temp = new Profile();
                temp.FeatureId = 0;
                temp.ProfileParentId = profile.ProfileId;
                temp.ProfileName = profile.ProfileName;
                temp.TimeCreated = DateTime.Now;
//                temp.UpdatedByUser = User.Identity.GetUserName();
                db.Profiles.Add(temp);
                db.SaveChanges();
                return RedirectToAction("Detail", "Profile", new { id = profile.ProfileId });
            }

            return View(profile);
        }

        public ActionResult CreateCheckList(int id)
        {
            var model = new Profile();
            model.ProfileId = id;
            return View(model);
        }

        // POST: Profile/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateCheckList(Profile profile)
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
                var temp = new Profile();
                temp.ProfileUrl = profile.FileUpload;
                temp.FeatureId = 0;
                temp.ProfileParentId = profile.ProfileId;
                temp.ProfileName = profile.ProfileName;
                temp.TimeCreated = DateTime.Now;
                temp.UpdatedByUser = User.Identity.GetUserName();
                db.Profiles.Add(temp);
                db.SaveChanges();
                return RedirectToAction("CheckList", "Profile", new { id = profile.ProfileId });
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
            Profile profile = db.Profiles.Find(id);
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
        public ActionResult Edit(Profile profile)
        {
            if (ModelState.IsValid)
            {
                profile.TimeCreated = DateTime.Now;
                profile.UpdatedByUser = User.Identity.GetUserName();
                profile.ProfileParentId = 0;
                db.Entry(profile).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index", "Profile", new { id = profile.FeatureId });
            }
            return View(profile);
        }

        // GET: Profile/Edit/5
        public ActionResult EditDetail(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Profile profile = db.Profiles.Find(id);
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
        public ActionResult EditDetail(Profile profile)
        {
            if (ModelState.IsValid)
            {
                profile.TimeCreated = DateTime.Now;
                profile.UpdatedByUser = User.Identity.GetUserName();
                profile.ProfileParentId = profile.ProfileParentId;
                profile.FeatureId =0;
                db.Entry(profile).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Detail", "Profile", new { id = profile.ProfileParentId });
            }
            return View(profile);
        }

        public ActionResult EditCheckList(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Profile profile = db.Profiles.Find(id);
            profile.FileUpload = profile.ProfileUrl;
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
        public ActionResult EditCheckList(Profile profile)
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
                    profile.ProfileUrl = url;
                }
                profile.ProfileUrl = profile.FileUpload;
                profile.TimeCreated = DateTime.Now;
                profile.UpdatedByUser = User.Identity.GetUserName();
                profile.ProfileParentId = profile.ProfileParentId;
                profile.FeatureId = 0;
                db.Entry(profile).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("CheckList", "Profile", new { id = profile.ProfileParentId });
            }
            return View(profile);
        }

        public ActionResult DeleteConfirmed(long id)
        {
            Profile profile = db.Profiles.Find(id);
            db.Profiles.Remove(profile);
            db.SaveChanges();
            return RedirectToAction("Index", "Profile", new { id = profile.FeatureId });
        }

        public ActionResult DeleteDetailConfirmed(long id)
        {
            Profile profile = db.Profiles.Find(id);
            db.Profiles.Remove(profile);
            db.SaveChanges();
            return RedirectToAction("Detail", "Profile", new { id = profile.ProfileParentId });
        }

        public ActionResult DeleteCheckListConfirmed(long id)
        {
            Profile profile = db.Profiles.Find(id);
            db.Profiles.Remove(profile);
            db.SaveChanges();
            return RedirectToAction("CheckList", "Profile", new { id = profile.ProfileParentId });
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

        public ActionResult FinishConfirmed(long id)
        {
            Profile profile = db.Profiles.Find(id);
            if (profile.UpdatedByUser != null)
            {
                profile.UpdatedByUser = null;
            }
            else
            {
                profile.UpdatedByUser = User.Identity.GetUserName();
            }
            db.SaveChanges();
            return RedirectToAction("Detail", "Profile", new { id = profile.ProfileParentId });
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
