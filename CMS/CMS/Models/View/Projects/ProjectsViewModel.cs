using System;
using System.ComponentModel.DataAnnotations;

namespace CMS.Models.View.Projects
{


  public class ProjectViewModel
    {

        public Nullable<long> FeatureId { get; set; }
        public string FeatureName { get; set; }
        public long ProjectId { get; set; }

      public string ProjectName { get; set; }

      public long DetailProjectId { get; set; }

      public string DetailProjectName { get; set; }

      public long SubDetailProjectId { get; set; }

      public string SubDetailProjectName { get; set; }
      public string UpdatedByUser { get; set; }

      public long CheckListId { get; set; }

      public string CheckListName { get; set; }


    }

   
}