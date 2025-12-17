using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.SmartApptMy.SQL.Models
{
    public class data_Customer
    {
        public int CustomerId { get; set; }
        public int BusinessId {  get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public DateTime CreatedAtUtc { get; set; }
    }
}
