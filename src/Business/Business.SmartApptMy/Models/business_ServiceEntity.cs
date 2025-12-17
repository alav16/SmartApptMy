using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.SmartApptMy.Models
{
    public class business_ServiceEntity
    {
        public int ServiceId { get; set; }
        public int BusinessId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int DurationMin { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
    }
}
