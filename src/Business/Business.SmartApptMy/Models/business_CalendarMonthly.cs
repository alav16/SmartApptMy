using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.SmartApptMy.Models
{
    public class business_CalendarMonthly
    {
        public DateOnly Date { get; set; }
        public bool IsHoliday {get; set;}
        public bool IsClosed { get; set;}
             
    }
}
