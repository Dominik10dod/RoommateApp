using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Identity;

namespace RoommateApp.Db.Entities
{
    public class User : IdentityUser<int>
    {
        public string Name { get; set; } = string.Empty;
        public ICollection<UserApartment> UserApartments { get; set; } = new List<UserApartment>();
    }
}