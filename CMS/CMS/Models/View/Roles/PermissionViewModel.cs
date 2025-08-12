using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;

namespace CMS.Models.View.Roles
{
  public class PermissionViewModel
    {
        public class PermissionDetail
        {
            [Display(Name = "Roles")]
            public List<AspNetRole> Roles { get; set; }
            [Display(Name = "PermissionRole")]
            public List<PermissionRole> PermissionRole { get; set; }

            //[Required(ErrorMessage = "Mật khẩu là trường bắt buộc nhập.")]
            //[StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
            //[DataType(DataType.Password)]
            //[Display(Name = "Password")]
            //public string Password { get; set; }

            //[DataType(DataType.Password)]
            //[Display(Name = "Confirm password")]
            //[Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
            //public string ConfirmPassword { get; set; }

            [Display(Name = "RoleSelected")]
            public string RoleId { get; set; }
        }

        public class PermissionRole
        {
            [Display(Name = "FeatureId")]
            public int FeatureId { get; set; }
            [Display(Name = "RoleId")]
            public string RoleId { get; set; }
            [Display(Name = "ModuleName")]
            public string ModuleName { get; set; }
            [Display(Name = "FeatureName")]
            public string FeatureName { get; set; }
            [Display(Name = "IsSelectedFeature")]
            public bool IsSelectedFeature { get; set; }
        }
    }
}