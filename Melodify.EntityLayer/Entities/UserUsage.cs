using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Melodify.EntityLayer.Entities
{
    public class UserUsage
    {
        public int UserUsageId { get; set; }

        public string UserId { get; set; } = string.Empty;
        public AppUser User { get; set; } = null!;

        public DateTime ListeningMonthStartUtc { get; set; }
        public int MonthlyListeningCount { get; set; }

        public DateTime SkipHourStartUtc { get; set; }
        public int HourlySkipCount { get; set; }

        public int ListeningsSinceLastAd { get; set; }
    }
}
