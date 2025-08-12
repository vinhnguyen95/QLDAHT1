using System;
using System.ComponentModel.DataAnnotations;

namespace CMS.Models.View.Projects
{


  public class CheckListsViewModel
    {

        public long CheckListProjectId { get; set; }

        public string CheckListProjectName { get; set; }


        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public Nullable<System.DateTime> TimeCreated { get; set; }


        public string UpdatedByUser { get; set; }
        public string CheckListProjectUrl { get; set; }
        public Nullable<long> SubDetailProjectId { get; set; }


        public string CheckListCode { get; set; }


        public string CheckListLevel { get; set; }


        public string CheckListSigner { get; set; }


        public Nullable<int> CheckListDocType { get; set; }


        public Nullable<int> CheckListType { get; set; }


        public string CheckListNote { get; set; }



    }

  public class CheckListFileUpload
  {
      public string FileName { get; set; }
      public string Status { get; set; }
      public string Messeage { get; set; }
    }
}