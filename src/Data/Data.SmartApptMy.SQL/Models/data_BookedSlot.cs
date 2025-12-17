using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.SmartApptMy.SQL.Models
{
    public class data_BookedSlot
    {
        public int BookingId { get; set; }
        public int BusinessId { get; set; }

        public int ServiceId { get; set; }

        public DateTime StartTime{get; set;}
        public DateTime EndTime { get; set; }

        public string? Name { get; set;}
        public string? Phone { get; set; }


    }
}
