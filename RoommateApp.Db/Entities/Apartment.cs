using System;
using System.Collections.Generic;

namespace RoommateApp.Db.Entities
{
    public class Apartment
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int RewardThreshold { get; set; } = 5000;
        public string RewardDescription { get; set; } = "Friday Pizza Night! 🍕";
        public string CustomColumnsJson { get; set; } = "[]";
        public string ResetSchedule { get; set; } = "Weekly";
        public DateTime? LastResetDate { get; set; }
        public string InviteCode { get; set; } = string.Empty;

        public ICollection<UserApartment> UserApartments { get; set; } = new List<UserApartment>();
    }
}