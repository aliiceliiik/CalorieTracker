using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalorieTracker.Data.Entities
{
    public class User
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = null!;
        public int Age { get; set; }
        public double HeightCm { get; set; }
        public double WeightKg { get; set; }
        public string Gender { get; set; } = "Unknown";

        public ICollection<ActivityLog> ActivityLogs { get; set; } = new List<ActivityLog>();
    }
}
