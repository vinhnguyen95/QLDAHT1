using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace CMS.Models
{
    public class CategoryModel
    {
        public long ID { get; set; }

        [Display(Name = "Tiêu đề")]
        [Required(ErrorMessage = "Trường này không được để trống")]
        public string Title { get; set; }

        [Display(Name = "Meta Title")]
        [Required(ErrorMessage = "Trường này không được để trống")]
        public string MetaTitle { get; set; }
        public string Images { get; set; }

        [Display(Name = "Mô tả")]
        public string Description { get; set; }

        [Display(Name = "Thứ tự")]
        [Required(ErrorMessage = "Trường này không được để trống")]
        public Nullable<int> Order { get; set; }
        public Nullable<long> ParentID { get; set; }

        public Nullable<System.DateTime> CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public Nullable<System.DateTime> UpdatedDate { get; set; }
        public string UpdatedBy { get; set; }

        [Display(Name = "Meta Keywords")]
        public string MetaKeywords { get; set; }

        [Display(Name = "Meta Description")]
        public string MetaDescription { get; set; }

        [Display(Name = "Trạng thái")]
        public bool Status { get; set; }
        public Nullable<bool> IsIntroduced { get; set; }
        public string LanguageCode { get; set; }
    }
}