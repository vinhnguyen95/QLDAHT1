using System.ComponentModel.DataAnnotations;

namespace CMS.Models.View.Roles
{
  public class RolesViewModel
    {
        [Display(Name ="RoleId")]
        public string RoleId { get; set; }
        [Required(ErrorMessage = "Bạn cần nhập tên nhóm NSD!")]
        [StringLength(255, ErrorMessage = "Tên nhóm NSD chỉ được nhập tối đa 255 kí tự")]
        [Display(Name = "RoleGroup")]
        public string RoleName { get; set; }
        [Display(Name = "IsSelectedGroup")]
        public bool IsSelected { get; set; }
    }

  public class ProjectRolesViewModel
    {
      [Display(Name = "ProjectId")]
      public long ProjectId { get; set; }

      [StringLength(255, ErrorMessage = "Tên chỉ được nhập tối đa 255 kí tự")]
      [Display(Name = "GroupProjectName")]
      public string GroupProjectName { get; set; }

      [StringLength(255, ErrorMessage = "Tên chỉ được nhập tối đa 255 kí tự")]
      [Display(Name = "ProjectName")]
      public string ProjectName { get; set; }
      [Display(Name = "IsSelectedGroup")]
      public bool IsSelected { get; set; }
  }

    public class SearchUserViewModel
    {
        [Display(Name = "RoleId")]
        public string RoleId { get; set; }
        [StringLength(255, ErrorMessage = "Tên nhóm NSD chỉ được nhập tối đa 255 kí tự")]
        [Display(Name = "UserName")]
        public string UserName { get; set; }
        
    }
}