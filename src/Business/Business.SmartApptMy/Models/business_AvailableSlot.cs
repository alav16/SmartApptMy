using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.SmartApptMy.Models
{
    public class business_AvailableSlot
    {
        public int BusinessId { get; set; }

        public int ServiceId { get; set; }

        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

        public bool IsHoliday { get; set; }
    }
}
