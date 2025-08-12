using System;
using System.Collections.Generic;

namespace CMS.Models.View.Roles
{
  public class AspNetUserViewModel
    {
        public string Id { get; set; }
        public string Email { get; set; }
        public bool EmailConfirmed { get; set; }
        public string PasswordHash { get; set; }
        public string SecurityStamp { get; set; }
        public string PhoneNumber { get; set; }
        public bool PhoneNumberConfirmed { get; set; }
        public bool TwoFactorEnabled { get; set; }
        public Nullable<System.DateTime> LockoutEndDateUtc { get; set; }
        public bool LockoutEnabled { get; set; }
        public int AccessFailedCount { get; set; }
        public string UserName { get; set; }
        public Nullable<byte> Status { get; set; }
        public Nullable<int> OrganizationId { get; set; }
        public Nullable<int> ChangePassFirstTime { get; set; }
        public string FullName { get; set; }
        public string StatusType { get; set; }

        public ICollection<AspNetRole> AspNetRoles { get; set; }
    }
}