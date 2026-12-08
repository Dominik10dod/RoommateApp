using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.Generic;

namespace RoommateApp.Bll.DTOs
{
    public class ApartmentDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int RewardThreshold { get; set; }
        public string RewardDescription { get; set; } = "Friday Pizza Night! 🍕";
        public List<string> CustomColumns { get; set; } = new();
        public string ResetSchedule { get; set; } = string.Empty;
        public string InviteCode { get; set; } = string.Empty;
    }
}