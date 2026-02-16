using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalorieTracker.Data.Entities
{
    public class ActivityLog
    {
        public int ActivityLogId { get; set; }

        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public int ActivityTypeId { get; set; }
        public ActivityType ActivityType { get; set; } = null!;

        public int DurationMinutes { get; set; }
        public DateTime ActivityDate { get; set; } = DateTime.Today;
    }
}
