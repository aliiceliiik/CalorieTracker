using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalorieTracker.Data.Entities
{
    public class ActivityType
    {
        public int ActivityTypeId { get; set; }
        public string Name { get; set; } = null!;
        public double Met { get; set; }  

        public ICollection<ActivityLog> ActivityLogs { get; set; } = new List<ActivityLog>();
    }
}
