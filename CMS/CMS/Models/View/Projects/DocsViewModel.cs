using System;
using System.ComponentModel.DataAnnotations;

namespace CMS.Models.View.Projects
{


  public class DocsViewModel
    {

        public Nullable<long> FeatureId { get; set; }
        public string FeatureName { get; set; }
        public long DocId { get; set; }

      public string DocName { get; set; }

      public long ChildId { get; set; }

      public string ChildName { get; set; }


    }

   
}