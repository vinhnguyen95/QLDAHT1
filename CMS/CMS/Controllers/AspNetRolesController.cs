using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using CMS.Models;
using CMS.Models.View.Roles;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using System.Threading.Tasks;
using System.Collections.Generic;
using System;

namespace CMS.Controllers
{
  public class AspNetRolesController : BaseController
    {
        private CMSEntities db = new CMSEntities();

        // GET: AspNetRoles
        public async Task<ActionResult> Index()
        {
            return View(await db.AspNetRoles.Where(x => x.Name != "Administrators").OrderBy(x => x.Name).ToListAsync());
        }

        // GET: AspNetRoles/Details/5
        public async Task<ActionResult> Details(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            AspNetRole aspNetRole = await db.AspNetRoles.FindAsync(id);
            if (aspNetRole == null)
            {
                return HttpNotFound();
            }
            return View(aspNetRole);
        }

        // GET: AspNetRoles/Create
        public ActionResult Create()
        {
            var roles = new RolesViewModel();
            return View(roles);
        }

        // POST: AspNetRoles/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "RoleId,RoleName")] RolesViewModel aspNetRole)
        {
            if (ModelState.IsValid)
            {
                var RoleManager = new RoleManager<IdentityRole>(
                  new RoleStore<IdentityRole>());
                var role = RoleManager.FindByName(aspNetRole.RoleName);
                if (role != null)
                {
                    ViewBag.Error = "Nhóm NSD đã tồn tại!";
                    return View(aspNetRole);
                }
                var roleresult = await RoleManager.CreateAsync(new IdentityRole(aspNetRole.RoleName));
                var newRole = await db.AspNetRoles.SingleOrDefaultAsync(x => x.Name == aspNetRole.RoleName);
                var listFeature = await db.Features.ToListAsync();
                foreach(var feature in listFeature)
                {
                    var temp = new Permission();
                    temp.UpdatedByUser = User.Identity.Name;
                    temp.FeatureId = feature.FeatureId;
                    temp.Role_Id = newRole.Id;
                    temp.Status = false;
                    temp.TimeCreated= DateTime.Now;
                    db.Permissions.Add(temp);
                }
                db.SaveChanges();
                return RedirectToAction("Index");
                
            }
            else
            {
                return View(aspNetRole);
            }
        }

        // GET: AspNetRoles/Edit/5
        public async Task<ActionResult> Edit(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            AspNetRole aspNetRole = await db.AspNetRoles.FindAsync(id);
            if (aspNetRole == null)
            {
                return HttpNotFound();
            }
            RolesViewModel role = new RolesViewModel();
            role.RoleId = aspNetRole.Id;
            role.RoleName = aspNetRole.Name;
            return View(role);
        }

        // POST: AspNetRoles/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "RoleId, RoleName")] RolesViewModel aspNetRole)
        {
            if (ModelState.IsValid)
            {
                AspNetRole role = new AspNetRole();
                role.Id = aspNetRole.RoleId;
                role.Name = aspNetRole.RoleName;
                db.Entry(role).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(aspNetRole);
        }

        // GET: AspNetRoles/Delete/5
        public async Task<ActionResult> Delete(string id)
        {
            //if (id == null)
            //{
            //    return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            //}
            //AspNetRole aspNetRole = await db.AspNetRoles.FindAsync(id);
            //if (aspNetRole == null)
            //{
            //    return HttpNotFound();
            //}
            //db.AspNetRoles.Remove(aspNetRole);


            //return RedirectToAction("Index");
            TempData["Error"] = null;
            var RoleManager = new RoleManager<IdentityRole>(
                  new RoleStore<IdentityRole>());
            try
            {
                var roleresult = await RoleManager.DeleteAsync(new IdentityRole(id));
            }
            catch (Exception e)
            {
                TempData["Error"] = "Bạn không thể xóa bản ghi vừa rồi do đang được sử dụng trong các chức năng khác!";
                return RedirectToAction("Index");
            }

            return RedirectToAction("Index");
        }

        // POST: AspNetRoles/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(string id)
        {
            var RoleManager = new RoleManager<IdentityRole>(
                  new RoleStore<IdentityRole>());
            try
            {
                var roleresult = await RoleManager.DeleteAsync(new IdentityRole(id));
            }
            catch (Exception e)
            {
                ViewBag.Error = "Có người, hoặc tính năng được dùng thuộc nhóm này, không thể xóa";
                return RedirectToAction("Index");
            }
            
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
