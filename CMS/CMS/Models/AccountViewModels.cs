using CMS.Models.View.Roles;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;

namespace CMS.Models
{
    public class AccountView
    {

    }

    public class ExternalLoginConfirmationViewModel
    {
        [Required]
        [Display(Name = "Email")]
        public string Email { get; set; }
    }

    public class ExternalLoginListViewModel
    {
        public string ReturnUrl { get; set; }
    }

    public class SendCodeViewModel
    {
        public string SelectedProvider { get; set; }
        public ICollection<System.Web.Mvc.SelectListItem> Providers { get; set; }
        public string ReturnUrl { get; set; }
        public bool RememberMe { get; set; }
    }

    public class VerifyCodeViewModel
    {
        [Required]
        public string Provider { get; set; }

        [Required]
        [Display(Name = "Code")]
        public string Code { get; set; }
        public string ReturnUrl { get; set; }

        [Display(Name = "Remember this browser?")]
        public bool RememberBrowser { get; set; }

        public bool RememberMe { get; set; }
    }

    public class ForgotViewModel
    {
        [Required]
        [Display(Name = "Email")]
        public string Email { get; set; }
    }

    public class LoginViewModel
    {
        [Required(ErrorMessage = "Tên đăng nhập là trường bắt buộc nhập.")]
        [Display(Name = "UserName")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Mật khẩu là trường bắt buộc nhập.")]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [Display(Name = "Remember me?")]
        public bool RememberMe { get; set; }
    }

    public class RegisterViewModel
    {

        [Required(ErrorMessage ="Không được để trống mật khẩu")]
        [StringLength(100, ErrorMessage = "Mật khẩu phải dài tối thiểu 8 kí tự.", MinimumLength = 8)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "Nhập lại mật khẩu không đúng")]
        public string ConfirmPassword { get; set; }

        public string Id { get; set; }

        [Required(ErrorMessage = "Mã đăng nhập là trường bắt buộc nhập.")]
        [StringLength(255, ErrorMessage = "Mã đăng nhập chỉ được nhập tối đa 255 kí tự")]
        [Display(Name = "UserName")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Tên là trường bắt buộc nhập.")]
        [StringLength(255, ErrorMessage = "Tên đầy đủ chỉ được nhập tối đa 255 kí tự")]
        [Display(Name = "FullName")]
        public string FullName { get; set; }

        [Display(Name = "ChangePassFirstTime")]
        public bool ChangePassFirstTime { get; set; }
        [Display(Name = "Status")]
        public byte Status { get; set; }

        public Collection<RolesViewModel> Roles { get; set; }
        public Collection<ProjectRolesViewModel> ProjectRoles { get; set; }

        //[Required(ErrorMessage = "Mật khẩu là trường bắt buộc nhập.")]
        //[StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        //[DataType(DataType.Password)]
        //[Display(Name = "Password")]
        //public string Password { get; set; }

        //[DataType(DataType.Password)]
        //[Display(Name = "Confirm password")]
        //[Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        //public string ConfirmPassword { get; set; }

        [Display(Name = "PhoneNumber")]
        public string PhoneNumber { get; set; }
    }

    public class UserViewModel
    {
        public string Id { get; set; }

        [Required(ErrorMessage = "UserName là trường bắt buộc nhập.")]
        [StringLength(255, ErrorMessage = "User chỉ được nhập tối đa 255 kí tự")]
        [Display(Name = "UserName")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Tên là trường bắt buộc nhập.")]
        [StringLength(255, ErrorMessage = "Tên đầy đủ chỉ được nhập tối đa 255 kí tự")]
        [Display(Name = "FullName")]
        public string FullName { get; set; }

        [Display(Name = "ChangePassFirstTime")]
        public bool ChangePassFirstTime { get; set; }
        [Display(Name = "Status")]
        public byte Status { get; set; }

        public Collection<RolesViewModel> Roles { get; set; }
        public Collection<ProjectRolesViewModel> ProjectRoles { get; set; }

        //[Required(ErrorMessage = "Mật khẩu là trường bắt buộc nhập.")]
        //[StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        //[DataType(DataType.Password)]
        //[Display(Name = "Password")]
        //public string Password { get; set; }

        //[DataType(DataType.Password)]
        //[Display(Name = "Confirm password")]
        //[Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        //public string ConfirmPassword { get; set; }

        [Display(Name = "PhoneNumber")]
        public string PhoneNumber { get; set; }
    }

    public class ResetPasswordViewModel
    {
        [Required]
        [Display(Name = "UserName")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Không được để trống mật khẩu")]
        [StringLength(100, ErrorMessage = "Mật khẩu phải dài tối thiểu 8 kí tự.", MinimumLength = 8)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "Nhập lại mật khẩu không đúng")]
        public string ConfirmPassword { get; set; }

        public string Code { get; set; }
    }

    public class ForgotPasswordViewModel
    {
        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }
    }
}
