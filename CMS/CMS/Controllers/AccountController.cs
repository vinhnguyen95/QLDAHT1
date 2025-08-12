using System;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;
using CMS.Models;
using System.Collections.Generic;
using System.Data.Entity;
using System.Collections.ObjectModel;
using CMS.Models.View.Roles;
using System.Security.Claims;
using log4net;

namespace CMS.Controllers
{
    [Authorize]
    public class AccountController : BaseController
    {
        private ApplicationSignInManager _signInManager;
        private ApplicationUserManager _userManager;

        private ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private CMSEntities dbContext;

        public AccountController()
        {
            dbContext = new CMSEntities();
        }

        public AccountController(ApplicationUserManager userManager, ApplicationSignInManager signInManager)
        {
            UserManager = userManager;
            SignInManager = signInManager;
        }

        public ApplicationSignInManager SignInManager
        {
            get
            {
                return _signInManager ?? HttpContext.GetOwinContext().Get<ApplicationSignInManager>();
            }
            private set
            {
                _signInManager = value;
            }
        }

        public ApplicationUserManager UserManager
        {
            get
            {
                return _userManager ?? HttpContext.GetOwinContext().GetUserManager<ApplicationUserManager>();
            }
            private set
            {
                _userManager = value;
            }
        }

        //Get /Account
        public async Task<ActionResult> Index()
        {
            return View(await dbContext.AspNetUsers.ToListAsync());
        }
        //
        // GET: /Account/Login
        [AllowAnonymous]
        public ActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        //
        // POST: /Account/Login
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Login(LoginViewModel model, string returnUrl)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var user = UserManager.Find(model.UserName, model.Password);

            
            // This doesn't count login failures towards account lockout
            // To enable password failures to trigger account lockout, change to shouldLockout: true
            //add claim containing authorized paths
            //var identity = UserManager.CreateIdentity(user, DefaultAuthenticationTypes.ApplicationCookie);

            //var authorizedPathStr = string.Join("_", user.GetAuthorizedPaths());
            //identity.AddClaims(new[] {
            //    new Claim("authorizedPaths", authorizedPathStr)
            //});

            if (user != null)
            {
                if(user.Status == 0)
                {
                    ModelState.AddModelError("UserName", "Mã đăng nhập này đã ngừng hoạt động.");
                    return View(model);
                }
                

                var lAccessPath = dbContext.Proc_Get_PermissionByUserId(user.Id).ToList();

                var strAccessPath = "home,account,manage,project,profile,doc,";

                foreach(var oPath in lAccessPath)
                {
                    strAccessPath += oPath.AccessPath.ToLower().Trim() + ",";
                }

                var ident = UserManager.CreateIdentity(user,
                    DefaultAuthenticationTypes.ApplicationCookie);
                ident.AddClaims(new[] {
                    new Claim("authorizedPaths", strAccessPath)
                });
                AuthenticationManager.SignIn(
                    new AuthenticationProperties() { IsPersistent = true },
                    ident);

                if (user.ChangePassFirstTime == 1)
                {
                    return RedirectToAction("ChangePassword", "Manage", new { userName = model.UserName });
                }

                log.Info(string.Format("User dang nhap: {0}", model.UserName));
                return RedirectToLocal(returnUrl);
            }

            ModelState.AddModelError("UserName", "Sai thông tin đăng nhập.");
            return View(model);

            //var result = await SignInManager.PasswordSignInAsync(model.UserName, model.Password, model.RememberMe, shouldLockout: false);
            //switch (result)
            //{
            //    case SignInStatus.Success:
            //        return RedirectToLocal(returnUrl);
            //    case SignInStatus.LockedOut:
            //        return View("Lockout");
            //    case SignInStatus.RequiresVerification:
            //        return RedirectToAction("SendCode", new { ReturnUrl = returnUrl, RememberMe = model.RememberMe });
            //    case SignInStatus.Failure:
            //        //AddErrors(result);
            //        return View(model);
            //    default:
            //        ModelState.AddModelError("", "Invalid login attempt.");
            //        return View(model);
            //}
        }

        //
        // GET: /Account/VerifyCode
        [AllowAnonymous]
        public async Task<ActionResult> VerifyCode(string provider, string returnUrl, bool rememberMe)
        {
            // Require that the user has already logged in via username/password or external login
            if (!await SignInManager.HasBeenVerifiedAsync())
            {
                return View("Error");
            }
            return View(new VerifyCodeViewModel { Provider = provider, ReturnUrl = returnUrl, RememberMe = rememberMe });
        }

        //
        // POST: /Account/VerifyCode
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> VerifyCode(VerifyCodeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // The following code protects for brute force attacks against the two factor codes. 
            // If a user enters incorrect codes for a specified amount of time then the user account 
            // will be locked out for a specified amount of time. 
            // You can configure the account lockout settings in IdentityConfig
            var result = await SignInManager.TwoFactorSignInAsync(model.Provider, model.Code, isPersistent: model.RememberMe, rememberBrowser: model.RememberBrowser);
            switch (result)
            {
                case SignInStatus.Success:
                    return RedirectToLocal(model.ReturnUrl);
                case SignInStatus.LockedOut:
                    return View("Lockout");
                case SignInStatus.Failure:
                default:
                    ModelState.AddModelError("", "Invalid code.");
                    return View(model);
            }
        }

        //
        // GET: /Account/Register
        [AllowAnonymous]
        public async Task<ActionResult> Register()
        {
//            var user = new ApplicationUser() { UserName = "vinhnq", Email = "vinhnq" + "@email.com" };
//            var result = await UserManager.CreateAsync(user, "123456aA@");
//            if (result.Succeeded)
//            {
//
//            }
            var lRole = dbContext.AspNetRoles.ToList();
            var temp = new Collection<RolesViewModel>();
            var tempProject = new Collection<ProjectRolesViewModel>();

            RegisterViewModel model = new RegisterViewModel();
            List<AspNetRole> roles = await dbContext.AspNetRoles.ToListAsync();
            var projects = (from f in dbContext.Features
                join p in dbContext.Projects on f.FeatureId equals p.FeatureId
                select new ProjectRolesViewModel()
                {
                    ProjectId = p.ProjectId,
                    GroupProjectName = f.Name,
                    ProjectName = p.ProjectName
                }).AsEnumerable().ToList();
            var size = roles.Count;

            for (int i = 0; i < size; i++)
            {
                var roleTemp = new RolesViewModel();
                roleTemp.RoleId = roles[i].Id;
                roleTemp.RoleName = roles[i].Name;
                roleTemp.IsSelected = false;

                temp.Add(roleTemp);
            }

            for (int i = 0; i < projects.Count; i++)
            {
                var projectTemp = new ProjectRolesViewModel();
                projectTemp.ProjectId = projects[i].ProjectId;
                projectTemp.ProjectName = projects[i].ProjectName;
                projectTemp.GroupProjectName = projects[i].GroupProjectName;
                
                tempProject.Add(projectTemp);
            }
            model.Roles = temp;
            model.ProjectRoles = tempProject;
            model.Status = 1;

            return View(model);
        }

        //
        // POST: /Account/Register
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                if(dbContext.AspNetUsers.Where(x=>x.UserName == model.UserName).Count()>0)
                {
                    ModelState.AddModelError("UserName", "Đã tồn tại Mã đăng nhập này!");
                    return View(model);
                }
                var changePass = 0;
                if (model.ChangePassFirstTime == true)
                {
                    changePass = 1;
                }
                var check = await UserManager.FindByNameAsync(model.UserName);
                var user = new ApplicationUser() { UserName = model.UserName, Email = model.UserName + "@email.com", PhoneNumber = "", ChangePassFirstTime = changePass, Status = model.Status, FullName = model.FullName };
                var result = await UserManager.CreateAsync(user, model.Password);
                if (result.Succeeded)
                {
                    int size = model.Roles.Count;
                    var beforRole = await UserManager.GetRolesAsync(user.Id);
                    UserManager.RemoveFromRoles(user.Id, beforRole.ToArray());
                    if (model.Roles != null)
                    {
                        for (int i = 0; i < model.Roles.Count; i++)
                        {
                            if (model.Roles[i].IsSelected)
                            {
                                UserManager.AddToRole(user.Id, model.Roles[i].RoleName);
                            }
                        }
                    }
                    

                    if (model.ProjectRoles != null)
                    {
                        for (int i = 0; i < model.ProjectRoles.Count; i++)
                        {

                            if (model.ProjectRoles[i].IsSelected)
                            {
                                var temp = new PermissionProject();
                                temp.ProjectId = model.ProjectRoles[i].ProjectId;
                                temp.UserId = user.Id;
                                temp.TimeCreated = DateTime.Now;
                                temp.UpdatedByUser = user.UserName;
                                dbContext.PermissionProjects.Add(temp);
                            }
                        }
                    }
                    
                    dbContext.SaveChanges();


                    //await SignInManager.SignInAsync(user, isPersistent:false, rememberBrowser:false);

                    // For more information on how to enable account confirmation and password reset please visit http://go.microsoft.com/fwlink/?LinkID=320771
                    // Send an email with this link
                    // string code = await UserManager.GenerateEmailConfirmationTokenAsync(user.Id);
                    // var callbackUrl = Url.Action("ConfirmEmail", "Account", new { userId = user.Id, code = code }, protocol: Request.Url.Scheme);
                    // await UserManager.SendEmailAsync(user.Id, "Confirm your account", "Please confirm your account by clicking <a href=\"" + callbackUrl + "\">here</a>");
                    return RedirectToAction("Index", "Manage");
                }

                switch (result.Errors.FirstOrDefault())
                {
                    case "Passwords must be at least 8 characters. Passwords must have at least one non letter or digit character.":
                        ModelState.AddModelError("Password", "Mật khẩu ít nhất phải 8 kí tự. Mật khẩu phải có ít nhất một ký tự không phải chữ cái hoặc chữ số!");
                        break;
                    case "Passwords must have at least one non letter or digit character.":
                        ModelState.AddModelError("Password", "Mật khẩu phải có ít nhất một ký tự không phải chữ cái hoặc chữ số!");
                        break;
                    default:
                        AddErrors(result);
                        break;
                }

                //var lObject = dbContext.Organizations.ToList();
                IList<SelectListItem> items = new List<SelectListItem>();
                //foreach (var obj in lObject)
                //{
                //    items.Add(new SelectListItem { Text = obj.OrganizationName, Value = obj.Id.ToString() });
                //}
                //ViewBag.ListItem = items;
                AddErrors(result);
            }
            // If we got this far, something failed, redisplay form
            return View(model);
        }

        [AllowAnonymous]
        public async Task<ActionResult> UserDetail(string user)
        {
            try
            {
                var result = UserManager.FindById(user);
                UserViewModel model = new UserViewModel();
                model.Id = result.Id;
                model.UserName = result.UserName;
                model.FullName = result.FullName;
                model.Status = result.Status;
                if (result.ChangePassFirstTime == 0)
                {
                    model.ChangePassFirstTime = false;
                }
                else
                {
                    model.ChangePassFirstTime = true;
                }

                var temp = new Collection<RolesViewModel>();
                var tempProject = new Collection<ProjectRolesViewModel>();

                List<AspNetRole> roles = await dbContext.AspNetRoles.ToListAsync();

                var size = roles.Count;

                for (int i = 0; i < size; i++)
                {
                    var roleTemp = new RolesViewModel();
                    roleTemp.RoleId = roles[i].Id;
                    roleTemp.RoleName = roles[i].Name;
                    foreach (var role in result.Roles)
                    {
                        if (role.RoleId == roles[i].Id)
                        {
                            roleTemp.IsSelected = true;
                            break;
                        }
                        else
                        {
                            roleTemp.IsSelected = false;
                        }

                    }
                    temp.Add(roleTemp);
                }

                var projects = (from f in dbContext.Features
                                join p in dbContext.Projects on f.FeatureId equals p.FeatureId
                                select new ProjectRolesViewModel()
                                {
                                    ProjectId = p.ProjectId,
                                    GroupProjectName = f.Name,
                                    ProjectName = p.ProjectName
                                }).AsEnumerable().ToList();

                var projectRoles = await dbContext.PermissionProjects.Where(x => x.UserId == user).ToListAsync();

                for (int i = 0; i < projects.Count; i++)
                {
                    var projectTemp = new ProjectRolesViewModel();
                    projectTemp.ProjectId = projects[i].ProjectId;
                    projectTemp.ProjectName = projects[i].ProjectName;
                    projectTemp.GroupProjectName = projects[i].GroupProjectName;
                    foreach (var project in projectRoles)
                    {
                        if (project.ProjectId == projects[i].ProjectId)
                        {
                            projectTemp.IsSelected = true;
                            break;
                        }
                        else
                        {
                            projectTemp.IsSelected = false;
                        }

                    }
                    tempProject.Add(projectTemp);
                }
                model.Roles = temp;
                model.ProjectRoles = tempProject;
                ViewBag.Status = model.Status;
                return View(model);
            }
            catch (Exception e)
            {
                return RedirectToAction("CheckPermission", "Home");
            }
            
        }


        //
        // POST: /Account/Register
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> UserDetail(UserViewModel model)
        {
            if (ModelState.IsValid)
            {
                //var user = new ApplicationUser { Id = model.Id, UserName = model.UserName, Email = model.Email, PhoneNumber = model.PhoneNumber };
                var user = UserManager.FindById(model.Id);
                user.UserName = model.UserName;
                user.FullName = model.FullName;
                user.ChangePassFirstTime = model.ChangePassFirstTime == true ? 1 : 0;
                user.Status = model.Status;
                //user.Email = model.Email;
                user.PhoneNumber = "";
                user.LockoutEnabled = false;

                var result = await UserManager.UpdateAsync(user);
                if (result.Succeeded)
                {
                    //await SignInManager.SignInAsync(user, isPersistent:false, rememberBrowser:false);

                    // For more information on how to enable account confirmation and password reset please visit http://go.microsoft.com/fwlink/?LinkID=320771
                    // Send an email with this link
                    // string code = await UserManager.GenerateEmailConfirmationTokenAsync(user.Id);
                    // var callbackUrl = Url.Action("ConfirmEmail", "Account", new { userId = user.Id, code = code }, protocol: Request.Url.Scheme);
                    // await UserManager.SendEmailAsync(user.Id, "Confirm your account", "Please confirm your account by clicking <a href=\"" + callbackUrl + "\">here</a>");
                    var beforRole = await UserManager.GetRolesAsync(user.Id);
                    UserManager.RemoveFromRoles(user.Id, beforRole.ToArray());
                    if (model.Roles != null)
                    {
                        for (int i = 0; i < model.Roles.Count; i++)
                        {
                            if (model.Roles[i].IsSelected)
                            {
                                UserManager.AddToRole(user.Id, model.Roles[i].RoleName);
                            }
                        }
                    }
                    
                    var delTemp = dbContext.PermissionProjects.Where(x => x.UserId == user.Id).ToList();
                    dbContext.PermissionProjects.RemoveRange(delTemp);
                    if (model.ProjectRoles != null)
                    {
                        for (int i = 0; i < model.ProjectRoles.Count; i++)
                        {

                            if (model.ProjectRoles[i].IsSelected)
                            {
                                var temp = new PermissionProject();
                                temp.ProjectId = model.ProjectRoles[i].ProjectId;
                                temp.UserId = user.Id;
                                temp.TimeCreated = DateTime.Now;
                                temp.UpdatedByUser = user.UserName;
                                dbContext.PermissionProjects.Add(temp);
                            }
                        }
                    }
                    dbContext.SaveChanges();
                    return RedirectToAction("Index", "Manage");
                }
                else
                {
                    AddErrors(result);
                }
            }
            ViewBag.Status = model.Status;
            return View(model);
            // If we got this far, something failed, redisplay form

        }

        //
        // GET: /Account/ConfirmEmail
        [AllowAnonymous]
        public async Task<ActionResult> ConfirmEmail(string userId, string code)
        {
            if (userId == null || code == null)
            {
                return View("Error");
            }
            var result = await UserManager.ConfirmEmailAsync(userId, code);
            return View(result.Succeeded ? "ConfirmEmail" : "Error");
        }

        //
        // GET: /Account/ForgotPassword
        [AllowAnonymous]
        public ActionResult ForgotPassword()
        {
            return View();
        }

        //
        // POST: /Account/ForgotPassword
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await UserManager.FindByNameAsync(model.Email);
                if (user == null || !(await UserManager.IsEmailConfirmedAsync(user.Id)))
                {
                    // Don't reveal that the user does not exist or is not confirmed
                    return View("ForgotPasswordConfirmation");
                }

                // For more information on how to enable account confirmation and password reset please visit http://go.microsoft.com/fwlink/?LinkID=320771
                // Send an email with this link
                // string code = await UserManager.GeneratePasswordResetTokenAsync(user.Id);
                // var callbackUrl = Url.Action("ResetPassword", "Account", new { userId = user.Id, code = code }, protocol: Request.Url.Scheme);		
                // await UserManager.SendEmailAsync(user.Id, "Reset Password", "Please reset your password by clicking <a href=\"" + callbackUrl + "\">here</a>");
                // return RedirectToAction("ForgotPasswordConfirmation", "Account");
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }

        //
        // GET: /Account/ForgotPasswordConfirmation
        [AllowAnonymous]
        public ActionResult ForgotPasswordConfirmation()
        {
            return View();
        }

        //
        // GET: /Manage/ChangePassword
        public ActionResult ChangePassword()
        {
            return View();
        }

        //
        // POST: /Manage/ChangePassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var result =
                await UserManager.ChangePasswordAsync(User.Identity.GetUserId(), model.OldPassword, model.NewPassword);
            if (result.Succeeded)
            {
                var user = await UserManager.FindByIdAsync(User.Identity.GetUserId());

                if (user != null)
                {
                    user.ChangePassFirstTime = 0;
                    await UserManager.UpdateAsync(user);
                    await SignInManager.SignInAsync(user, false, false);
                }

                return RedirectToAction("Index", "Home");
            }

            switch (result.Errors.FirstOrDefault())
            {
                case
                    "Passwords must be at least 8 characters. Passwords must have at least one non letter or digit character."
                    :
                    AddErrors(new IdentityResult(
                        "Mật khẩu ít nhất phải 8 kí tự. Mật khẩu phải có ít nhất một ký tự không phải chữ cái hoặc chữ số!"));
                    break;
                case "Passwords must have at least one non letter or digit character.":
                    AddErrors(new IdentityResult("Mật khẩu phải có ít nhất một ký tự không phải chữ cái hoặc chữ số!"));
                    break;
                case "Incorrect password.":
                    AddErrors(new IdentityResult("Mật khẩu cũ bị nhập sai!"));
                    break;
                default:
                    AddErrors(result);
                    break;
            }

            //AddErrors(new IdentityResult("Mật khẩu cũ bị nhập sai!"));
            return View(model);
        }

        //
        // GET: /Account/ResetPassword
        [AllowAnonymous]
        public ActionResult ResetPassword(string code)
        {
            return code == null ? View("Error") : View();
        }

        //
        // POST: /Account/ResetPassword
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var user = await UserManager.FindByNameAsync(model.UserName);
            if (user == null)
            {
                // Don't reveal that the user does not exist
                return RedirectToAction("ResetPasswordConfirmation", "Account");
            }
            var result = await UserManager.ResetPasswordAsync(user.Id, model.Code, model.Password);
            if (result.Succeeded)
            {
                return RedirectToAction("ResetPasswordConfirmation", "Account");
            }
            AddErrors(result);
            return View();
        }

        //
        // GET: /Account/ResetPasswordConfirmation
        [AllowAnonymous]
        public ActionResult ResetPasswordConfirmation()
        {
            return View();
        }

        //
        // POST: /Account/ExternalLogin
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult ExternalLogin(string provider, string returnUrl)
        {
            // Request a redirect to the external login provider
            return new ChallengeResult(provider, Url.Action("ExternalLoginCallback", "Account", new { ReturnUrl = returnUrl }));
        }

        //
        // GET: /Account/SendCode
        [AllowAnonymous]
        public async Task<ActionResult> SendCode(string returnUrl, bool rememberMe)
        {
            var userId = await SignInManager.GetVerifiedUserIdAsync();
            if (userId == null)
            {
                return View("Error");
            }
            var userFactors = await UserManager.GetValidTwoFactorProvidersAsync(userId);
            var factorOptions = userFactors.Select(purpose => new SelectListItem { Text = purpose, Value = purpose }).ToList();
            return View(new SendCodeViewModel { Providers = factorOptions, ReturnUrl = returnUrl, RememberMe = rememberMe });
        }

        //
        // POST: /Account/SendCode
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> SendCode(SendCodeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }

            // Generate the token and send it
            if (!await SignInManager.SendTwoFactorCodeAsync(model.SelectedProvider))
            {
                return View("Error");
            }
            return RedirectToAction("VerifyCode", new { Provider = model.SelectedProvider, ReturnUrl = model.ReturnUrl, RememberMe = model.RememberMe });
        }

        //
        // GET: /Account/ExternalLoginCallback
        [AllowAnonymous]
        public async Task<ActionResult> ExternalLoginCallback(string returnUrl)
        {
            var loginInfo = await AuthenticationManager.GetExternalLoginInfoAsync();
            if (loginInfo == null)
            {
                return RedirectToAction("Login");
            }

            // Sign in the user with this external login provider if the user already has a login
            var result = await SignInManager.ExternalSignInAsync(loginInfo, isPersistent: false);
            switch (result)
            {
                case SignInStatus.Success:
                    return RedirectToLocal(returnUrl);
                case SignInStatus.LockedOut:
                    return View("Lockout");
                case SignInStatus.RequiresVerification:
                    return RedirectToAction("SendCode", new { ReturnUrl = returnUrl, RememberMe = false });
                case SignInStatus.Failure:
                default:
                    // If the user does not have an account, then prompt the user to create an account
                    ViewBag.ReturnUrl = returnUrl;
                    ViewBag.LoginProvider = loginInfo.Login.LoginProvider;
                    return View("ExternalLoginConfirmation", new ExternalLoginConfirmationViewModel { Email = loginInfo.Email });
            }
        }

        //
        // POST: /Account/ExternalLoginConfirmation
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ExternalLoginConfirmation(ExternalLoginConfirmationViewModel model, string returnUrl)
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Manage");
            }

            if (ModelState.IsValid)
            {
                // Get the information about the user from the external login provider
                var info = await AuthenticationManager.GetExternalLoginInfoAsync();
                if (info == null)
                {
                    return View("ExternalLoginFailure");
                }
                var user = new ApplicationUser { UserName = model.Email, Email = model.Email };
                var result = await UserManager.CreateAsync(user);
                if (result.Succeeded)
                {
                    result = await UserManager.AddLoginAsync(user.Id, info.Login);
                    if (result.Succeeded)
                    {
                        await SignInManager.SignInAsync(user, isPersistent: false, rememberBrowser: false);
                        return RedirectToLocal(returnUrl);
                    }
                }
                AddErrors(result);
            }

            ViewBag.ReturnUrl = returnUrl;
            return View(model);
        }

        //
        // POST: /Account/LogOff
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LogOff()
        {
            AuthenticationManager.SignOut(DefaultAuthenticationTypes.ApplicationCookie);
            return RedirectToAction("Index", "Home");
        }

        public ActionResult SetPassword(string userId)
        {
            SetPasswordViewModel model = new SetPasswordViewModel();
            model.UserId = userId;
            return View(model);
        }

        //
        // POST: /Manage/SetPassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> SetPassword(SetPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {

                var token = await UserManager.GeneratePasswordResetTokenAsync(model.UserId);

                var result = await UserManager.ResetPasswordAsync(model.UserId, token, model.NewPassword);
                if (result.Succeeded)
                {
                    var user = await UserManager.FindByIdAsync(User.Identity.GetUserId());
                    if (user != null) await SignInManager.SignInAsync(user, false, false);
                    return RedirectToAction("Index", "Manage");
                }

                AddErrors(result);
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }

        //
        // GET: /Account/ExternalLoginFailure
        [AllowAnonymous]
        public ActionResult ExternalLoginFailure()
        {
            return View();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_userManager != null)
                {
                    _userManager.Dispose();
                    _userManager = null;
                }

                if (_signInManager != null)
                {
                    _signInManager.Dispose();
                    _signInManager = null;
                }
            }

            base.Dispose(disposing);
        }

        #region Helpers
        // Used for XSRF protection when adding external logins
        private const string XsrfKey = "XsrfId";

        private IAuthenticationManager AuthenticationManager
        {
            get
            {
                return HttpContext.GetOwinContext().Authentication;
            }
        }

        private void AddErrors(IdentityResult result)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error);
            }
        }

        private ActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction("Index", "Home", new { area = "Admin" });
        }

        internal class ChallengeResult : HttpUnauthorizedResult
        {
            public ChallengeResult(string provider, string redirectUri)
                : this(provider, redirectUri, null)
            {
            }

            public ChallengeResult(string provider, string redirectUri, string userId)
            {
                LoginProvider = provider;
                RedirectUri = redirectUri;
                UserId = userId;
            }

            public string LoginProvider { get; set; }
            public string RedirectUri { get; set; }
            public string UserId { get; set; }

            public override void ExecuteResult(ControllerContext context)
            {
                var properties = new AuthenticationProperties { RedirectUri = RedirectUri };
                if (UserId != null)
                {
                    properties.Dictionary[XsrfKey] = UserId;
                }
                context.HttpContext.GetOwinContext().Authentication.Challenge(properties, LoginProvider);
            }
        }
        #endregion
    }
}