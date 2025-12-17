using System;
using System.Collections.Generic;
using System.IO.Pipes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.SmartApptMy.SQL.Models
{
    public class data_Booking
    {
        public int BookingId { get; set; }
        public int BusinessId { get; set; }
        public int ServiceId {  get; set; }
        public int CustomerId {  get; set; }
        public DateTime StartAtUtc { get; set; }
        public DateTime EndAtUtc { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? Notes {  get; set; }
        public DateTime CreatedAtUtc { get; set; }


        public DateTime? UpdatedAtUtc { get; set; }
    }
}
