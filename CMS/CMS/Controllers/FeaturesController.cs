using System.Data.Entity;
using System.Threading.Tasks;
using System.Net;
using System.Web.Mvc;
using CMS.Models;
using System.Linq;
using System.IO;
using System.Data.SqlClient;
using System.Collections.Generic;

namespace CMS.Controllers
{
  public class FeaturesController : BaseController
    {
        private CMSEntities db = new CMSEntities();

        // GET: Features
        public async Task<ActionResult> Index()
        {
            //var features = db.Features.Include(f => f.Module); 
            //return View(await features.ToListAsync());
            var roles = await db.AspNetRoles.Where(x=>x.Name != "Administrators").ToListAsync();
            return View(roles);
        }

        // GET: Features/Details/5
        public async Task<ActionResult> Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Feature feature = await db.Features.FindAsync(id);
            if (feature == null)
            {
                return HttpNotFound();
            }
            return View(feature);
        }

        // GET: Features/Create
        public ActionResult Create()
        {
            ViewBag.ModuleId = new SelectList(db.Modules, "ModuleId", "Name");
            return View();
        }

        // POST: Features/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "FeatureId,ModuleId,Name,Description,AccessPath,TimeCreated,TimeUpdated,UpdatedByUser")] Feature feature)
        {
            if (ModelState.IsValid)
            {
                db.Features.Add(feature);
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            ViewBag.ModuleId = new SelectList(db.Modules, "ModuleId", "Name", feature.ModuleId);
            return View(feature);
        }

        // GET: Features/Edit/5
        public async Task<ActionResult> Edit(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var roles = new List<AspNetRole>();
            roles = await db.AspNetRoles.ToListAsync();

            var model = (from f in db.Features
                         join p in db.Permissions on f.FeatureId equals p.FeatureId into p_join
                         from p in p_join.DefaultIfEmpty()
                         join r in db.AspNetRoles on new { Role_Id = p.Role_Id } equals new { Role_Id = r.Id } into r_join
                         from r in r_join.DefaultIfEmpty()
                         where
                           r.Id == id.ToString()
                        select new
                        {
                            ModuleName = f.Module.Name,
                            f.FeatureId,
                            FeatureName = f.Name,
                            RoleId = r.Id,
                            SelectedFeature = (bool?)p.Status
                        }).AsEnumerable().Select(x => new Models.View.Roles.PermissionViewModel.PermissionRole()
                        {
                            ModuleName = x.ModuleName,
                            FeatureId = (int) x.FeatureId,
                            FeatureName = x.FeatureName,
                            RoleId = x.RoleId,
                            IsSelectedFeature = (bool?) x.SelectedFeature ?? true
                        }).ToList();
            var permissionDetail = new Models.View.Roles.PermissionViewModel.PermissionDetail { Roles = roles, PermissionRole = model , RoleId =  id};
            //if (feature == null)
            //{
            //    return HttpNotFound();
            //}
            //ViewBag.ModuleId = new SelectList(db.Modules, "ModuleId", "Name", feature.ModuleId);

            return View(permissionDetail);
        }

        // POST: Features/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "")] Models.View.Roles.PermissionViewModel.PermissionDetail model)
        {
            if (ModelState.IsValid)
            {
                foreach (var permission in model.PermissionRole)
                {

                    var temp = await db.Permissions.SingleOrDefaultAsync(x => x.FeatureId == permission.FeatureId && x.Role_Id == permission.RoleId);

                    //var update = await db.Database.ExecuteSqlCommandAsync("update Permission set Status = @Status where FeatureId = @FeatureId and Role_Id = '@RoleId'", 
                    //    new SqlParameter("@Status", permission.IsSelectedFeature),
                    //    new SqlParameter("@FeatureId", permission.FeatureId),
                    //    new SqlParameter("@RoleId", permission.RoleId));
                    temp.UpdatedByUser = User.Identity.Name;
                    temp.Status = permission.IsSelectedFeature;
                    db.SaveChanges();
                }
                
                return RedirectToAction("Edit","Features", new { id = model.PermissionRole[0].RoleId });
            }
            return RedirectToAction("Edit", "Features", new { id = model.PermissionRole[0].RoleId });
        }

        // GET: Features/Delete/5
        public async Task<ActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Feature feature = await db.Features.FindAsync(id);
            if (feature == null)
            {
                return HttpNotFound();
            }
            return View(feature);
        }

        // POST: Features/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(long id)
        {
            Feature feature = await db.Features.FindAsync(id);
            db.Features.Remove(feature);
            await db.SaveChangesAsync();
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
