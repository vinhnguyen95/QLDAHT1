using System;
using System.ComponentModel.DataAnnotations;

namespace CMS.Models.View.Projects
{


  public class ProfilesViewModel
    {

        public Nullable<long> FeatureId { get; set; }
        public string FeatureName { get; set; }
        public long ProfileId { get; set; }

      public string ProfileName { get; set; }

      public long ChildId { get; set; }

      public string ChildName { get; set; }
    public string UpdatedByUser { get; set; }

    }

   
}