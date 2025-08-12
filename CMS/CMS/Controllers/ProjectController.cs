using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using CMS.Models;
using CMS.Models.View.Projects;
using ICSharpCode.SharpZipLib.Zip;
using Microsoft.AspNet.Identity;
using OfficeOpenXml;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Logical;
using OfficeOpenXml.Style;

namespace CMS.Controllers
{
    public class ProjectController : BaseController
    {
        private CMSEntities db = new CMSEntities();

        // GET: Project
        public ActionResult Index(int id)
        {
            try
            {
                var userId = User.Identity.GetUserId();
                var model =
                    (from pr in db.Projects
                        join pp in db.PermissionProjects on pr.ProjectId equals pp.ProjectId
                        where pp.UserId == userId && pr.FeatureId == id
                        select new 
                        {
                            ProjectId = pr.ProjectId,
                            ProjectCode = pr.ProjectCode,
                            ProjectName = pr.ProjectName,
                            TimeCreated = pr.TimeCreated,
                            UpdatedByUser = pr.UpdatedByUser
                        }).AsEnumerable().Select(x=> new Project
                    {
                        ProjectId = x.ProjectId,
                        ProjectCode = x.ProjectCode,
                        ProjectName = x.ProjectName,
                        TimeCreated = x.TimeCreated,
                        UpdatedByUser = x.UpdatedByUser
                        }).OrderByDescending(x=>x.TimeCreated).ToList();
                //                db.Projects.Where(x => x.FeatureId == id).ToList();
                ViewBag.GroupProject = db.Features.SingleOrDefault(x => x.FeatureId == id);
                return View(model);
            }
            catch (Exception e)
            {
                return RedirectToAction("CheckPermission", "Home");
            }
            
        }

        public ActionResult Detail(int id)
        {
            List<Proc_GetList_DetailProject_Result> model = db.Proc_GetList_DetailProject(id).ToList();
//            var model = db.DetailProjects.Where(x => x.ProjectId == id).ToList();
            var projectInfo = (from p in db.Projects 
                join f in db.Features on p.FeatureId equals f.FeatureId
                where p.ProjectId == id
                select new ProjectViewModel()
                {
                    FeatureId = p.FeatureId,
                    FeatureName = f.Name,
                    ProjectName = p.ProjectName,
                    ProjectId = p.ProjectId,
                    UpdatedByUser = p.UpdatedByUser
                }).SingleOrDefault();
            ViewBag.ProjectInfo = projectInfo;

            
            return View(model);
        }

        public ActionResult SubDetail(int id)
        {
//            var model = db.SubDetailProjects.Where(x => x.DetailProjectId == id).ToList();
            List<Proc_GetList_SubDetailProject_Result> model = db.Proc_GetList_SubDetailProject(id).ToList();
            var projectInfo = (from  d in db.DetailProjects 
                join p in db.Projects on d.ProjectId equals p.ProjectId
                join f in db.Features on p.FeatureId equals f.FeatureId
                     where d.DetailProjectId == id
                select new ProjectViewModel()
                {
                    FeatureId = p.FeatureId,
                    FeatureName = f.Name,
                    ProjectName = p.ProjectName,
                    ProjectId = p.ProjectId,
                    DetailProjectName = d.DetailProjectName,
                    DetailProjectId = d.DetailProjectId,
                    UpdatedByUser = d.UpdatedByUser
                }).SingleOrDefault();
            ViewBag.ProjectInfo = projectInfo;

            
            return View(model);
        }

        public ActionResult CheckList(int id)
        {
//            var model = db.CheckListProjects.Where(x => x.SubDetailProjectId == id && x.CheckListDocType > 0).ToList();
            var model = (from p in db.CheckListProjects.Where(x => x.SubDetailProjectId == id && ( x.CheckListDocType > 0 || x.CheckListDocType == null))
                         join c in db.CheckListProjects.Where(x => x.CheckListDocType == -1).GroupBy(p => p.SubDetailProjectId)
                .Select(g => new { CheckListProjectId = g.Key, Count = g.Count() }) on p.CheckListProjectId equals c.CheckListProjectId
                    into checkList
                from cl in checkList.DefaultIfEmpty()
                select new 
                {
                    CheckListProjectName = p.CheckListProjectName,
                    CheckListCode = p.CheckListCode,
                    CheckListLevel = p.CheckListLevel,
                    CheckListSigner = p.CheckListSigner,
                    CheckListDocType = p.CheckListDocType,
                    CheckListType = p.CheckListType,
                    CheckListNote = p.CheckListNote,
                    TimeCreated = p.TimeCreated,
                    UpdatedByUser = p.UpdatedByUser,
                    CheckListProjectUrl = p.CheckListProjectUrl,
                    CheckListProjectId = p.CheckListProjectId,
                    TotalAppendix = cl.Count == null ? 0 : cl.Count
                }).AsEnumerable().Select(x=> new CheckListProject()
            {
                CheckListProjectName = x.CheckListProjectName,
                CheckListCode = x.CheckListCode,
                CheckListLevel = x.CheckListLevel,
                CheckListSigner = x.CheckListSigner,
                CheckListDocType = x.CheckListDocType,
                CheckListType = x.CheckListType,
                CheckListNote = x.CheckListNote,
                TimeCreated = x.TimeCreated,
                UpdatedByUser = x.UpdatedByUser,
                CheckListProjectUrl = x.CheckListProjectUrl,
                CheckListProjectId = x.CheckListProjectId,
                TotalAppendix = x.TotalAppendix,
                TimeUploaded = new FileInfo(Path.Combine(x.CheckListProjectUrl)).CreationTime
                }).OrderBy(x=>x.TimeCreated).ToList();
            var projectInfo = (
                from sd in db.SubDetailProjects
                join d in db.DetailProjects on sd.DetailProjectId equals d.DetailProjectId
                join p in db.Projects on d.ProjectId equals p.ProjectId
                join f in db.Features on p.FeatureId equals f.FeatureId
                where sd.SubDetailProjectId == id
                select new ProjectViewModel()
                {
                    FeatureId = p.FeatureId,
                    FeatureName = f.Name,
                    ProjectName = p.ProjectName,
                    ProjectId = p.ProjectId,
                    DetailProjectName = d.DetailProjectName,
                    DetailProjectId = d.DetailProjectId,
                    SubDetailProjectId = sd.SubDetailProjectId,
                    SubDetailProjectName = sd.SubDetailProjectName,
                    UpdatedByUser = d.UpdatedByUser
                }).SingleOrDefault();
            ViewBag.ProjectInfo = projectInfo;

            var listCheckDocType = db.CheckListDocTypes;
            ViewBag.CheckDocType = listCheckDocType;

            var listCheckType = db.CheckListTypes;
            ViewBag.CheckType = listCheckType;

            return View(model);
        }

        public ActionResult G(int id)
        {
            var model = db.CheckListProjects.Where(x => x.SubDetailProjectId == id && x.CheckListDocType == 0).OrderBy(x=>x.CheckListCode).ToList();
            var projectInfo = (from d in db.DetailProjects
                join p in db.Projects on d.ProjectId equals p.ProjectId
                join f in db.Features on p.FeatureId equals f.FeatureId
                where d.DetailProjectId == id
                select new ProjectViewModel()
                {
                    FeatureId = p.FeatureId,
                    FeatureName = f.Name,
                    ProjectName = p.ProjectName,
                    ProjectId = p.ProjectId,
                    DetailProjectName = d.DetailProjectName,
                    DetailProjectId = d.DetailProjectId,
                    UpdatedByUser = d.UpdatedByUser
                }).SingleOrDefault();
            ViewBag.ProjectInfo = projectInfo;
            return View(model);
        }

        public ActionResult Appendix(int id)
        {
            var model = db.CheckListProjects.Where(x => x.SubDetailProjectId == id && x.CheckListDocType == -1).OrderBy(x => x.CheckListCode).ToList();
            var projectInfo = (
                from c in db.CheckListProjects 
                join sd in db.SubDetailProjects on c.SubDetailProjectId equals sd.SubDetailProjectId
                join d in db.DetailProjects on sd.DetailProjectId equals d.DetailProjectId
                join p in db.Projects on d.ProjectId equals p.ProjectId
                join f in db.Features on p.FeatureId equals f.FeatureId
                where c.CheckListProjectId == id
                select new ProjectViewModel()
                {
                    FeatureId = p.FeatureId,
                    FeatureName = f.Name,
                    ProjectName = p.ProjectName,
                    ProjectId = p.ProjectId,
                    DetailProjectName = d.DetailProjectName,
                    DetailProjectId = d.DetailProjectId,
                    SubDetailProjectId = sd.SubDetailProjectId,
                    SubDetailProjectName = sd.SubDetailProjectName,
                    CheckListId = c.CheckListProjectId,
                    CheckListName =  c.CheckListProjectName,
                    UpdatedByUser = d.UpdatedByUser
                }).SingleOrDefault();
            ViewBag.ProjectInfo = projectInfo;
            return View(model);
        }

        // GET: TestProject/Create
        public ActionResult Create(int id)
        {
            var model = new Project();
            model.FeatureId = id;
            return View(model);
        }

        // POST: TestProject/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ProjectName, ProjectCode, FeatureId, ProjectId, ProjectYear")] Project project)
        {
            if (ModelState.IsValid)
            {
                DateTime dt = DateTime.ParseExact(project.ProjectYear, "yyyy", CultureInfo.InvariantCulture);
                var tempProject = new Project();
                tempProject.ProjectCode = project.ProjectCode;
                tempProject.ProjectName = project.ProjectName;
                tempProject.FeatureId = project.FeatureId;
                tempProject.TimeCreated = dt;
                tempProject.ProjectYear = project.ProjectYear;
                tempProject.UpdatedByUser = User.Identity.GetUserName();
                db.Projects.Add(tempProject);
                db.SaveChanges();

                //                tempProject.ProjectId = tempProject.ProjectId; get new id gen after create
                if (!User.IsInRole("Administrators"))
                {
                    var tempPerProject = new PermissionProject();
                    tempPerProject.ProjectId = tempProject.ProjectId;
                    tempPerProject.UserId = User.Identity.GetUserId();
                    tempPerProject.TimeCreated = DateTime.Now;
                    tempPerProject.UpdatedByUser = User.Identity.GetUserName();
                    db.PermissionProjects.Add(tempPerProject);
                    db.SaveChanges();
                }

                var listUserAdmin = db.AspNetRoles.SingleOrDefault(x => x.Name == "Administrators").AspNetUsers.ToList();
                var listPer = new List<PermissionProject>();
                foreach (var item in listUserAdmin)
                {
                    var tempPer = new PermissionProject();
                    tempPer.ProjectId = tempProject.ProjectId;
                    tempPer.UserId = item.Id;
                    tempPer.TimeCreated = DateTime.Now;
                    tempPer.UpdatedByUser = User.Identity.GetUserName();
                    listPer.Add(tempPer);
                }
                db.PermissionProjects.AddRange(listPer);
                db.SaveChanges();

                var listDetailProject = db.Contents.Where(x => x.ParentId == 1).OrderBy(x => x.DisplayOrder).ToList().Select(x => new DetailProject()
                {
                    DetailProjectUrl = x.Code,
                    DetailProjectName = x.Name,
                    ProjectId = tempProject.ProjectId,
                    TimeCreated = DateTime.Now
                });

                db.DetailProjects.AddRange(listDetailProject);
                db.SaveChanges();

                return RedirectToAction("Index", "Project", new {id = project.FeatureId});
            }

            return View(project);
        }

        // GET: TestProject/Create
        public ActionResult CreateDetail(int id)
        {
            var model = new DetailProject();
            model.ProjectId = id;
            return View(model);
        }

        // POST: TestProject/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateDetail([Bind(Include = "DetailProjectName, DetailProjectUrl, DetailProjectId, ProjectId")] DetailProject project)
        {
            if (ModelState.IsValid)
            {
                var tempProject = new DetailProject();
                tempProject.DetailProjectUrl = project.DetailProjectUrl;
                tempProject.DetailProjectName = project.DetailProjectName;
                tempProject.ProjectId = project.ProjectId;
                tempProject.TimeCreated = DateTime.Now;
                tempProject.UpdatedByUser = User.Identity.GetUserName();
                db.DetailProjects.Add(tempProject);
                db.SaveChanges();

                return RedirectToAction("Detail", "Project", new { id = project.ProjectId });
            }

            return View(project);
        }

        // GET: TestProject/Create
        public ActionResult CreateSubDetail(int id)
        {
            var model = new SubDetailProject();
            model.DetailProjectId = id;
            return View(model);
        }

        // POST: TestProject/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateSubDetail([Bind(Include = "SubDetailProjectName, DetailProjectId, SubDetailProjectId, SubDetailProjectUrl")] SubDetailProject project)
        {
            if (ModelState.IsValid)
            {
                var tempProject = new SubDetailProject();
                tempProject.SubDetailProjectName = project.SubDetailProjectName;
                tempProject.SubDetailProjectUrl = project.SubDetailProjectUrl;
                tempProject.DetailProjectId = project.DetailProjectId;
                tempProject.TimeCreated = DateTime.Now;
                tempProject.UpdatedByUser = User.Identity.GetUserName();
                db.SubDetailProjects.Add(tempProject);
                db.SaveChanges();

                return RedirectToAction("SubDetail", "Project", new { id = project.DetailProjectId });
            }

            return View(project);
        }

        public ActionResult CreateCheckList(int id)
        {
            var model = new CheckListProject();
            model.SubDetailProjectId = id;
            var listCheckDocType = db.CheckListDocTypes.ToList();
            var selectCheckDocType = new List<SelectListItem>();
            foreach (var item in listCheckDocType) selectCheckDocType.Add(new SelectListItem { Text = item.CheckListDocName, Value = item.CheckListDocTypeId.ToString() });
            ViewBag.CheckDocType = selectCheckDocType;

            var listCheckType = db.CheckListTypes.ToList();
            var selectCheckType = new List<SelectListItem>();
            foreach (var item in listCheckType) selectCheckType.Add(new SelectListItem { Text = item.CheckListName, Value = item.CheckListTypeId.ToString() });
            ViewBag.CheckType = selectCheckType;
            return View(model);
        }

        // POST: TestProject/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
//        [ValidateAntiForgeryToken]
        public ActionResult CreateCheckList(CheckListProject project)
        {
            //            [Bind(Include = "CheckListProjectId,CheckListProjectName,SubDetailProjectId,CheckListCode,CheckListLevel,CheckListSigner,CheckListDocType,CheckListType,CheckListNote, Upload")]

            var listCheckDocType = db.CheckListDocTypes.ToList();
            var selectCheckDocType = new List<SelectListItem>();
            foreach (var item in listCheckDocType) selectCheckDocType.Add(new SelectListItem { Text = item.CheckListDocName, Value = item.CheckListDocTypeId.ToString() });
            ViewBag.CheckDocType = selectCheckDocType;

            var listCheckType = db.CheckListTypes.ToList();
            var selectCheckType = new List<SelectListItem>();
            foreach (var item in listCheckType) selectCheckType.Add(new SelectListItem { Text = item.CheckListName, Value = item.CheckListTypeId.ToString() });
            ViewBag.CheckType = selectCheckType;
            
            if (ModelState.IsValid)
            {
                if (project.Upload != null)
                {
                    var fileName = project.Upload.FileName;
                    string fileExt = Path.GetExtension(fileName);
                    if (fileExt.ToUpper() != ".PDF")
                    {
                        ModelState.AddModelError("Upload", "Bạn cần tải lên file định dạng PDF!");
                        return View(project);
                    }
                    string path = Path.Combine(Server.MapPath("~/UploadedFiles"), fileName);
                    string url = Url.Content(Path.Combine("~/UploadedFiles/", fileName));
                    project.Upload.SaveAs(path);
                    project.FileUpload = url;
                }
                var tempProject = new CheckListProject();
                tempProject.SubDetailProjectId = project.SubDetailProjectId;
                tempProject.CheckListProjectName = project.CheckListProjectName;
                tempProject.CheckListCode = project.CheckListCode;
                tempProject.CheckListDocType = project.CheckListDocType;
                tempProject.CheckListType = project.CheckListType;
                tempProject.CheckListLevel = project.CheckListLevel;
                tempProject.CheckListSigner = project.CheckListSigner;
                tempProject.CheckListNote = project.CheckListNote;
                tempProject.CheckListProjectUrl = project.FileUpload;
                tempProject.TimeCreated = project.TimeCreated;
                tempProject.UpdatedByUser = User.Identity.GetUserName();
                db.CheckListProjects.Add(tempProject);
                db.SaveChanges();
                return RedirectToAction("CheckList", "Project", new { id = project.SubDetailProjectId });
            }

            return View(project);
        }

        public ActionResult UploadCheckList(int id)
        {
            var model = new CheckListProject();
            model.SubDetailProjectId = id;
            ViewBag.ListFileUpload = new List<CheckListFileUpload>();
            return View(model);
        }

        // POST: TestProject/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        //        [ValidateAntiForgeryToken]
        public ActionResult UploadCheckList(CheckListProject project)
        {
            var model = new List<CheckListFileUpload>();
            if (project.Uploads != null && project.Uploads.Length > 0)
            {
                
                foreach (var item in project.Uploads)
                {
                    if (item != null)
                    {
                        var fileName = item.FileName;
                        string fileExt = Path.GetExtension(fileName);
                        if (fileExt.ToUpper() != ".PDF")
                        {
//                            ModelState.AddModelError("Upload", "File " + fileName + ": không đúng định dạng PDF");
                            model.Add(new CheckListFileUpload()
                            {
                                FileName = fileName,
                                Status = "Thất bại",
                                Messeage = "Không đúng định dạng PDF",
                            });
                            continue;
                        }
                        string path = Path.Combine(Server.MapPath("~/UploadedFiles"), fileName);
                        string url = Url.Content(Path.Combine("~/UploadedFiles/", fileName));

                        var info = fileName.Split('.');
                        if (info.Length < 4)
                        {
                            //                        ModelState.AddModelError("Upload", "File "+ fileName + ": không đủ định dạng yêu cầu bao gồm: Ngày ký.Số hiệu.Tên công việc");
                            model.Add(new CheckListFileUpload()
                            {
                                FileName = fileName,
                                Status = "Thất bại",
                                Messeage = "Không đủ định dạng yêu cầu bao gồm: Ngày ký.Số hiệu.Tên công việc",
                            });
                            continue;
                        }
                        if (info[0] == "")
                        {
                            //                        ModelState.AddModelError("Upload", "File " + fileName + ": không được để trống NGÀY KÝ");
                            model.Add(new CheckListFileUpload()
                            {
                                FileName = fileName,
                                Status = "Thất bại",
                                Messeage = "KJhông được để trống NGÀY KÝ",
                            });
                            continue;
                        }
                        if (info[1] == "")
                        {
                            //                        ModelState.AddModelError("Upload", "File " + fileName + ": không được để trống SỐ HIỆU");
                            model.Add(new CheckListFileUpload()
                            {
                                FileName = fileName,
                                Status = "Thất bại",
                                Messeage = "Không được để trống SỐ HIỆU",
                            });
                            continue;
                        }
                        if (info[2] == "")
                        {
                            //                        ModelState.AddModelError("Upload", "File " + fileName + ": không được để trống TÊN CÔNG VIỆC");
                            model.Add(new CheckListFileUpload()
                            {
                                FileName = fileName,
                                Status = "Thất bại",
                                Messeage = "Không được để trống TÊN CÔNG VIỆC",
                            });
                            continue;
                        }
                        var date = DateTime.Now;
                        try
                        {
                            date = DateTime.ParseExact(info[0],
                                "yyMMdd",
                                CultureInfo.InvariantCulture);
                        }
                        catch (Exception e)
                        {
//                            ModelState.AddModelError("Upload", "File " + fileName + ": không đúng với định dạng ngày yêu cầu. Định dạng đúng: YYMMDD - Ví dụ 230821");
                            model.Add(new CheckListFileUpload()
                            {
                                FileName = fileName,
                                Status = "Thất bại",
                                Messeage = "Không đúng với định dạng ngày yêu cầu. Định dạng đúng: YYMMDD - Ví dụ 230821",
                            });
                            continue;
                        }

                        if (db.CheckListProjects.Count(x => x.CheckListProjectUrl.ToUpper() == url.ToUpper()) > 0)
                        {
                            model.Add(new CheckListFileUpload()
                            {
                                FileName = fileName,
                                Status = "Thất bại",
                                Messeage = "Đã tồn tại file trên hệ thống",
                            });
                            continue;
                        }



                        var tempProject = new CheckListProject();
                        tempProject.SubDetailProjectId = project.SubDetailProjectId;
                        tempProject.CheckListCode = info[1].Contains("_") ? info[1].Replace("_", "/") : info[1];
                        tempProject.CheckListProjectName = info[2];
                        tempProject.CheckListProjectUrl = url;
                        tempProject.CheckListDocType = 1;
                        tempProject.CheckListType = 1;
                        tempProject.TimeCreated = date;
                        tempProject.UpdatedByUser = User.Identity.GetUserName();
                        db.CheckListProjects.Add(tempProject);
                        db.SaveChanges();
                        item.SaveAs(path);
                        model.Add(new CheckListFileUpload()
                        {
                            FileName = fileName,
                            Status = "Thành công",
                            Messeage = "",
                        });
                    }
                    else
                    {
                        ModelState.AddModelError("Upload", "Bạn chưa chọn tài liệu");
                        ViewBag.ListFileUpload = model;
                        return View(project);
                    }
                }
                
            }
            ViewBag.ListFileUpload = model;
            return View(project);
        }

        public ActionResult CreateG(int id)
        {
            var model = new CheckListProject();
            model.SubDetailProjectId = id;
            var listCheckType = db.CheckListTypes.ToList();
            var selectCheckType = new List<SelectListItem>();
            foreach (var item in listCheckType) selectCheckType.Add(new SelectListItem { Text = item.CheckListName, Value = item.CheckListTypeId.ToString() });
            ViewBag.CheckType = selectCheckType;
            return View(model);
        }

        // POST: TestProject/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        //        [ValidateAntiForgeryToken]
        public ActionResult CreateG(CheckListProject project)
        {
            var listCheckType = db.CheckListTypes.ToList();
            var selectCheckType = new List<SelectListItem>();
            foreach (var item in listCheckType) selectCheckType.Add(new SelectListItem { Text = item.CheckListName, Value = item.CheckListTypeId.ToString() });
            ViewBag.CheckType = selectCheckType;

            if (ModelState.IsValid)
            {
                if (project.Upload != null)
                {
                    var fileName = project.Upload.FileName;
                    string fileExt = Path.GetExtension(fileName);
                    if (fileExt.ToUpper() != ".PDF" && fileExt.ToUpper() != ".ZIP" && fileExt.ToUpper() != ".RAR")
                    {
                        ModelState.AddModelError("Upload", "Bạn cần tải lên file định dạng!");
                        return View(project);
                    }
                    string path = Path.Combine(Server.MapPath("~/UploadedFiles"), fileName);
                    string url = Url.Content(Path.Combine("~/UploadedFiles/", fileName));
                    project.Upload.SaveAs(path);
                    project.FileUpload = url;
                }
                var tempProject = new CheckListProject();
                tempProject.SubDetailProjectId = project.SubDetailProjectId;
                tempProject.CheckListProjectName = project.CheckListProjectName;
                tempProject.CheckListCode = project.CheckListCode;
                tempProject.CheckListDocType = 0; // Danh mục G
                tempProject.CheckListType = project.CheckListType;
                tempProject.CheckListSigner = project.CheckListSigner;
                tempProject.CheckListNote = project.CheckListNote;
                tempProject.CheckListProjectUrl = project.FileUpload;
                tempProject.TimeCreated = project.TimeCreated;
                tempProject.UpdatedByUser = User.Identity.GetUserName();
                db.CheckListProjects.Add(tempProject);
                db.SaveChanges();
                return RedirectToAction("G", "Project", new { id = project.SubDetailProjectId });
            }

            return View(project);
        }

        public ActionResult CreateAppendix(int id)
        {
            var model = new CheckListProject();
            model.SubDetailProjectId = id;
            return View(model);
        }

        [HttpPost]
        //        [ValidateAntiForgeryToken]
        public ActionResult CreateAppendix(CheckListProject project)
        {
            if (ModelState.IsValid)
            {
                if (project.Upload != null)
                {
                    var fileName = project.Upload.FileName;
                    string fileExt = Path.GetExtension(fileName);
                    if (fileExt.ToUpper() != ".PDF")
                    {
                        ModelState.AddModelError("Upload", "Bạn cần tải lên file định dạng PDF!");
                        return View(project);
                    }
                    string path = Path.Combine(Server.MapPath("~/UploadedFiles"), fileName);
                    string url = Url.Content(Path.Combine("~/UploadedFiles/", fileName));
                    project.Upload.SaveAs(path);
                    project.FileUpload = url;
                }
                var tempProject = new CheckListProject();
                tempProject.SubDetailProjectId = project.SubDetailProjectId;
                tempProject.CheckListProjectName = project.CheckListProjectName;
                tempProject.CheckListCode = project.CheckListCode;
                tempProject.CheckListDocType = -1; // Phụ lục HĐ
                tempProject.CheckListNote = project.CheckListNote;
                tempProject.CheckListProjectUrl = project.FileUpload;
                tempProject.TimeCreated = project.TimeCreated;
                tempProject.UpdatedByUser = User.Identity.GetUserName();
                db.CheckListProjects.Add(tempProject);
                db.SaveChanges();
                return RedirectToAction("Appendix", "Project", new { id = project.SubDetailProjectId });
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
            project.ProjectYear = project.TimeCreated?.ToString("yyyy") ?? String.Empty;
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
        public ActionResult Edit(Project project)
        {
            if (ModelState.IsValid)
            {
                DateTime dt = DateTime.ParseExact(project.ProjectYear, "yyyy", CultureInfo.InvariantCulture);
                project.TimeCreated = dt;
                project.UpdatedByUser = User.Identity.GetUserName();
                db.Entry(project).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index", "Project", new { id = project.FeatureId });
            }
            return View(project);
        }

        public ActionResult EditDetail(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            DetailProject project = db.DetailProjects.Find(id);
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
        public ActionResult EditDetail(DetailProject project)
        {
            if (ModelState.IsValid)
            {
                db.Entry(project).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Detail", "Project", new { id = project.ProjectId });
            }
            return View(project);
        }

        public ActionResult EditSubDetail(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SubDetailProject project = db.SubDetailProjects.Find(id);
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
        public ActionResult EditSubDetail(SubDetailProject project)
        {
            if (ModelState.IsValid)
            {
                db.Entry(project).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("SubDetail", "Project", new { id = project.DetailProjectId });
            }
            return View(project);
        }

        public ActionResult EditCheckList(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            CheckListProject project = db.CheckListProjects.Find(id);
            if (project == null)
            {
                return HttpNotFound();
            }
            var listCheckDocType = db.CheckListDocTypes.ToList();
            var selectCheckDocType = new List<SelectListItem>();
            foreach (var item in listCheckDocType) selectCheckDocType.Add(new SelectListItem { Text = item.CheckListDocName, Value = item.CheckListDocTypeId.ToString(), Selected = (item.CheckListDocTypeId == project.CheckListDocType ? true : false)});
            ViewBag.CheckDocType = selectCheckDocType;

            var listCheckType = db.CheckListTypes.ToList();
            var selectCheckType = new List<SelectListItem>();
            foreach (var item in listCheckType) selectCheckType.Add(new SelectListItem { Text = item.CheckListName, Value = item.CheckListTypeId.ToString(), Selected = (item.CheckListTypeId == project.CheckListType ? true : false) });
            ViewBag.CheckType = selectCheckType;
            project.FileUpload = project.CheckListProjectUrl;

            return View(project);
        }

        // POST: TestProject/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditCheckList(CheckListProject project)
        {
            var listCheckDocType = db.CheckListDocTypes.ToList();
            var selectCheckDocType = new List<SelectListItem>();
            foreach (var item in listCheckDocType) selectCheckDocType.Add(new SelectListItem { Text = item.CheckListDocName, Value = item.CheckListDocTypeId.ToString() });
            ViewBag.CheckDocType = selectCheckDocType;

            var listCheckType = db.CheckListTypes.ToList();
            var selectCheckType = new List<SelectListItem>();
            foreach (var item in listCheckType) selectCheckType.Add(new SelectListItem { Text = item.CheckListName, Value = item.CheckListTypeId.ToString() });
            ViewBag.CheckType = selectCheckType;
            if (ModelState.IsValid)
            {
                if (project.Upload != null)
                {
                    var fileName = project.Upload.FileName;
                    string fileExt = Path.GetExtension(fileName);
                    if (fileExt.ToUpper() != ".PDF")
                    {
                        ModelState.AddModelError("Upload", "Bạn cần tải lên file định dạng PDF!");
                        return View(project);
                    }
                    string path = Path.Combine(Server.MapPath("~/UploadedFiles"), fileName);
                    string url = Url.Content(Path.Combine("~/UploadedFiles/", fileName));
                    project.Upload.SaveAs(path);
                    project.FileUpload = url;
                    project.CheckListProjectUrl = url;
                }

                project.CheckListProjectUrl = project.FileUpload;
                project.UpdatedByUser = User.Identity.GetUserName();
                db.Entry(project).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("CheckList", "Project", new { id = project.SubDetailProjectId });
            }
            return View(project);
        }

        public ActionResult EditG(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            CheckListProject project = db.CheckListProjects.Find(id);
            if (project == null)
            {
                return HttpNotFound();
            }

            var listCheckType = db.CheckListTypes.ToList();
            var selectCheckType = new List<SelectListItem>();
            foreach (var item in listCheckType) selectCheckType.Add(new SelectListItem { Text = item.CheckListName, Value = item.CheckListTypeId.ToString(), Selected = (item.CheckListTypeId == project.CheckListType ? true : false) });
            ViewBag.CheckType = selectCheckType;
            project.FileUpload = project.CheckListProjectUrl;

            return View(project);
        }

        // POST: TestProject/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditG(CheckListProject project)
        {

            var listCheckType = db.CheckListTypes.ToList();
            var selectCheckType = new List<SelectListItem>();
            foreach (var item in listCheckType) selectCheckType.Add(new SelectListItem { Text = item.CheckListName, Value = item.CheckListTypeId.ToString() });
            ViewBag.CheckType = selectCheckType;
            if (ModelState.IsValid)
            {
                if (project.Upload != null)
                {
                    var fileName = project.Upload.FileName;
                    string fileExt = Path.GetExtension(fileName);
                    if (fileExt.ToUpper() != ".PDF")
                    {
                        ModelState.AddModelError("Upload", "Bạn cần tải lên file định dạng PDF!");
                        return View(project);
                    }

                    string path = Path.Combine(Server.MapPath("~/UploadedFiles"), fileName);
                    string url = Url.Content(Path.Combine("~/UploadedFiles/", fileName));
                    project.Upload.SaveAs(path);
                    project.FileUpload = url;
                    project.CheckListProjectUrl = url;
                }

                project.CheckListDocType = 0;
                project.CheckListProjectUrl = project.FileUpload;
                project.UpdatedByUser = User.Identity.GetUserName();
                db.Entry(project).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("G", "Project", new { id = project.SubDetailProjectId });
            }
            return View(project);
        }

        public ActionResult EditAppendix(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            CheckListProject project = db.CheckListProjects.Find(id);
            if (project == null)
            {
                return HttpNotFound();
            }

            project.FileUpload = project.CheckListProjectUrl;

            return View(project);
        }

        // POST: TestProject/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditAppendix(CheckListProject project)
        {

            if (ModelState.IsValid)
            {
                if (project.Upload != null)
                {
                    var fileName = project.Upload.FileName;
                    string fileExt = Path.GetExtension(fileName);
                    if (fileExt.ToUpper() != ".PDF")
                    {
                        ModelState.AddModelError("Upload", "Bạn cần tải lên file định dạng PDF!");
                        return View(project);
                    }

                    string path = Path.Combine(Server.MapPath("~/UploadedFiles"), fileName);
                    string url = Url.Content(Path.Combine("~/UploadedFiles/", fileName));
                    project.Upload.SaveAs(path);
                    project.FileUpload = url;
                    project.CheckListProjectUrl = url;
                }

                project.CheckListDocType = -1;
                project.CheckListProjectUrl = project.FileUpload;
                project.UpdatedByUser = User.Identity.GetUserName();
                db.Entry(project).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Appendix", "Project", new { id = project.SubDetailProjectId });
            }
            return View(project);
        }

        public ActionResult DownloadFile(string filePath)
        {
            string fullName = Server.MapPath(filePath);

            byte[] fileBytes = GetFile(fullName);
            return File(
                fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, filePath);
        }

//        [HttpPost]
        public ActionResult DownloadZip(int id)
        {
            // EF6
            var files = (from p in db.Projects
                join d in db.DetailProjects on p.ProjectId equals d.ProjectId
                join s in db.SubDetailProjects on d.DetailProjectId equals s.DetailProjectId
                join c in db.CheckListProjects on s.SubDetailProjectId equals c.SubDetailProjectId
                where p.ProjectId == id && c.CheckListProjectUrl != null
                select new 
                {
                    CheckListProjectUrl = c.CheckListProjectUrl
                }).AsEnumerable().Select(x=> new CheckListProject()
            {
                CheckListProjectUrl = x.CheckListProjectUrl
            }).ToList();

            var fileName = string.Format("{0}_Project.zip", DateTime.Today.Date.ToString("dd-MM-yyyy") + "_1");
            var tempOutPutPath = Server.MapPath(Url.Content("/UploadedFiles/")) + fileName;
            
            using (ZipOutputStream s = new ZipOutputStream(System.IO.File.Create(tempOutPutPath)))
            {
                s.SetLevel(9); // 0-9, 9 being the highest compression  
            
                byte[] buffer = new byte[4096];

                for (int i = 0; i < files.Count; i++)
                {
                    ZipEntry entry = new ZipEntry(Path.GetFileName(files[i].CheckListProjectUrl));
                    entry.DateTime = DateTime.Now;
                    entry.IsUnicodeText = true;
                    s.PutNextEntry(entry);
            
                    using (FileStream fs = System.IO.File.OpenRead(Server.MapPath(files[i].CheckListProjectUrl)))
                    {
                        int sourceBytes;
                        do
                        {
                            sourceBytes = fs.Read(buffer, 0, buffer.Length);
                            s.Write(buffer, 0, sourceBytes);
                        } while (sourceBytes > 0);
                    }
                }
                s.Finish();
                s.Flush();
                s.Close();
            
            }
            
            byte[] finalResult = System.IO.File.ReadAllBytes(tempOutPutPath);
            if (System.IO.File.Exists(tempOutPutPath))
                System.IO.File.Delete(tempOutPutPath);
            
            if (finalResult == null || !finalResult.Any())
                throw new Exception(String.Format("No Files found"));
            
            return File(finalResult, "application/zip", fileName);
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
            DetailProject profile = db.DetailProjects.Find(id);
            profile.UpdatedByUser = User.Identity.GetUserName();
            db.SaveChanges();
            return RedirectToAction("Detail", "Project", new { id = profile.ProjectId });
        }

        public ActionResult DeleteConfirmed(long id)
        {
            Project profile = db.Projects.Find(id);
            db.Projects.Remove(profile);
            var projectInfo = (
                from p in db.Projects 
                join d in db.DetailProjects on p.ProjectId equals d.ProjectId
                join sd in db.SubDetailProjects on d.DetailProjectId equals sd.DetailProjectId
                join cl in db.CheckListProjects on sd.SubDetailProjectId equals cl.SubDetailProjectId
                where p.ProjectId == id
                select new 
                {
                    CheckListId = cl.CheckListProjectId,
                    CheckListProjectUrl = cl.CheckListProjectUrl
                }).AsEnumerable().ToList();
            foreach (var item in projectInfo)
            {
                var oldFile = Server.MapPath(item.CheckListProjectUrl);
                if (System.IO.File.Exists(oldFile))
                {
                    System.IO.File.Delete(oldFile);
                }

                db.CheckListProjects.Remove(db.CheckListProjects.Find(item.CheckListId));
            }
            db.SaveChanges();
            return RedirectToAction("Index", "Project", new { id = profile.FeatureId });
        }

        public ActionResult DeleteDetailConfirmed(long id)
        {
            DetailProject profile = db.DetailProjects.Find(id);
            db.DetailProjects.Remove(profile);
            var projectInfo = (
                from d in db.DetailProjects 
                join sd in db.SubDetailProjects on d.DetailProjectId equals sd.DetailProjectId
                join cl in db.CheckListProjects on sd.SubDetailProjectId equals cl.SubDetailProjectId
                where d.DetailProjectId == id
                select new
                {
                    CheckListId = cl.CheckListProjectId,
                    CheckListProjectUrl = cl.CheckListProjectUrl
                }).AsEnumerable().ToList();
            foreach (var item in projectInfo)
            {
                var oldFile = Server.MapPath(item.CheckListProjectUrl);
                if (System.IO.File.Exists(oldFile))
                {
                    System.IO.File.Delete(oldFile);
                }

                db.CheckListProjects.Remove(db.CheckListProjects.Find(item.CheckListId));
            }
            db.SaveChanges();
            return RedirectToAction("Detail", "Project", new { id = profile.ProjectId });
        }

        public ActionResult DeleteSubDetailConfirmed(long id)
        {
            SubDetailProject profile = db.SubDetailProjects.Find(id);
            db.SubDetailProjects.Remove(profile);
            var projectInfo = (
                from  sd in db.SubDetailProjects
                join cl in db.CheckListProjects on sd.SubDetailProjectId equals cl.SubDetailProjectId
                where sd.SubDetailProjectId == id
                select new
                {
                    CheckListId = cl.CheckListProjectId,
                    CheckListProjectUrl = cl.CheckListProjectUrl
                }).AsEnumerable().ToList();
            foreach (var item in projectInfo)
            {
                var oldFile = Server.MapPath(item.CheckListProjectUrl);
                if (System.IO.File.Exists(oldFile))
                {
                    System.IO.File.Delete(oldFile);
                }

                db.CheckListProjects.Remove(db.CheckListProjects.Find(item.CheckListId));
            }
            db.SaveChanges();
            return RedirectToAction("SubDetail", "Project", new { id = profile.DetailProjectId });
        }

        public ActionResult DeleteCheckListConfirmed(long id)
        {
            CheckListProject profile = db.CheckListProjects.Find(id);
            db.CheckListProjects.Remove(profile);
            db.SaveChanges();
//            string path = Path.Combine(Server.MapPath("~/UploadedFiles"), profile.CheckListProjectUrl);
//            var fullPath = Request.MapPath("~/UploadedFiles/" + profile.CheckListProjectUrl);
            var oldFile = Server.MapPath(profile.CheckListProjectUrl);
            if (System.IO.File.Exists(oldFile))
            {
                System.IO.File.Delete(oldFile);
            }
            return RedirectToAction("CheckList", "Project", new { id = profile.SubDetailProjectId });
        }

        public ActionResult DeleteGConfirmed(long id)
        {
            CheckListProject profile = db.CheckListProjects.Find(id);
            db.CheckListProjects.Remove(profile);
            db.SaveChanges();
            return RedirectToAction("G", "Project", new { id = profile.SubDetailProjectId });
        }

        public ActionResult DeleteAppendixConfirmed(long id)
        {
            CheckListProject profile = db.CheckListProjects.Find(id);
            db.CheckListProjects.Remove(profile);
            db.SaveChanges();
            return RedirectToAction("Appendix", "Project", new { id = profile.SubDetailProjectId });
        }

        public JsonResult UpdateCheckList(long id, string value, int column)
        {
            CheckListProject project = db.CheckListProjects.Find(id);
            if (column == 1)
            {
                project.CheckListProjectName = value;
            }
            if (column == 2)
            {
                project.CheckListCode = value;
            }
            if (column == 3)
            {
                project.TimeCreated = DateTime.ParseExact(value,
                    "dd/MM/yyyy",
                    CultureInfo.InvariantCulture); ;
            }
            if (column == 4)
            {
                project.CheckListLevel = value;
            }
            if (column == 5)
            {
                project.CheckListSigner = value;
            }
            if (column == 6)
            {
                project.CheckListDocType = Convert.ToInt32(value) ;
            }
            if (column == 7)
            {
                project.CheckListType = Convert.ToInt32(value);
            }
            if (column == 8)
            {
                project.CheckListNote = value;
            }
            db.SaveChanges();
            return Json(200);
        }

        public ActionResult Export(int id)
        {
            var localFilePath = HttpContext.Server.MapPath("~/Resources/Checklist.xlsx");
            FileInfo fNewFile = new FileInfo(localFilePath);
            using (var package = new ExcelPackage(fNewFile))
            {
                var ws = package.Workbook.Worksheets.First();
                ws.Column(1).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Column(4).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Column(7).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Column(8).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Column(9).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                var project = db.Projects.SingleOrDefault(x => x.ProjectId == id);
                ws.Cells["B" + 2].Value = "Tên dự án: " + project.ProjectName;
                ws.Cells["B" + 3].Value = "Mã dự án: " + project.ProjectCode;
                ws.Cells["B2"].Style.Font.Bold = true;
                ws.Cells["B3"].Style.Font.Bold = true;
                var detailProject = db.DetailProjects.Where(x => x.ProjectId == project.ProjectId && x.DetailProjectUrl != "G").OrderBy(x => x.DetailProjectUrl).ToList();
                int currentRow = 7;
                foreach (var item in detailProject)
                {
                    
                    ws.Cells["A" + currentRow].Value = item.DetailProjectUrl;
                    ws.Cells["B" + currentRow].Value = item.DetailProjectName;
                    ws.Cells["A" + currentRow].Style.Font.Bold = true;
                    ws.Cells["B" + currentRow].Style.Font.Bold = true;
                    currentRow++;
                    var subDetailProject = db.SubDetailProjects.Where(x => x.DetailProjectId == item.DetailProjectId).OrderBy(x=>x.SubDetailProjectUrl).ToList();
                    foreach (var subItem in subDetailProject)
                    {
                        ws.Cells["A" + currentRow ].Value = subItem.SubDetailProjectUrl;
                        ws.Cells["B" + currentRow].Value = subItem.SubDetailProjectName;
                        ws.Cells["A" + currentRow].Style.Font.Bold = true;
                        ws.Cells["B" + currentRow].Style.Font.Bold = true;
                        currentRow++;
//                        var checkListProject = (from c in db.CheckListProjects
//                            join ct in db.CheckListTypes on c.CheckListType equals ct.CheckListTypeId
//                            join cd in db.CheckListDocTypes on c.CheckListDocType equals cd.CheckListDocTypeId
//                            select new
//                            {
//                                CheckListProjectName = c.CheckListProjectName,
//                                CheckListCode = c.CheckListCode,
//                                TimeCreated = c.TimeCreated,
//                                CheckListLevel = c.CheckListLevel,
//                                CheckListSigner = c.CheckListSigner,
//                                CheckListNote = c.CheckListNote,
//                                CheckListDocName = cd.CheckListDocName,
//                                CheckListDocType = c.CheckListDocType
//
//                            }).AsEnumerable().ToList();
                        var checkListProject = db.CheckListProjects
                            .Where(x => x.SubDetailProjectId == subItem.SubDetailProjectId && (x.CheckListDocType > 0 || x.CheckListDocType == null)).OrderBy(x => x.TimeCreated).ToList();
                        var i = 1;
                        foreach (var childItem in checkListProject)
                        {
                            ws.Cells["A" + currentRow].Value = i;
                            ws.Cells["B" + currentRow].Value = childItem.CheckListProjectName;
                            ws.Cells["C" + currentRow].Value = childItem.CheckListCode;
                            ws.Cells["D" + currentRow].Value = childItem.TimeCreated?.ToString("dd-MM-yyyy") ?? "";
                            ws.Cells["E" + currentRow].Value = childItem.CheckListLevel;
                            ws.Cells["F" + currentRow].Value = childItem.CheckListSigner;
                            ws.Cells["G" + currentRow].Value = childItem.CheckListDocType == 1 ? "Bản Scan" : "Bản Ký số";
                            ws.Cells["H" + currentRow].Value = (childItem.CheckListType == 1 || childItem.CheckListType == 3) ? "x" : "";
                            ws.Cells["I" + currentRow].Value = (childItem.CheckListType == 2 || childItem.CheckListType == 3) ? "x" : "";
                            ws.Cells["J" + currentRow].Value = childItem.CheckListNote;
                            currentRow++;
                            i++;
                        }
                    }
                }

                var dataRange = ws.Cells["A" + 7 + ":J" + ws.Dimension.End.Row];
                dataRange.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                dataRange.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                dataRange.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                dataRange.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                return new FileContentResult(package.GetAsByteArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
                {
                    FileDownloadName = project.ProjectName + ".xlsx"
                };
            }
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