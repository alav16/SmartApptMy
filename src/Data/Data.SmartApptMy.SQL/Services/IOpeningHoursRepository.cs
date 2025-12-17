using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data.SmartApptMy.SQL.Models;

namespace Data.SmartApptMy.SQL.Services
{
    public interface IOpeningHoursRepository : ICrudRepository<data_OpeningHours>
    {
        Task<data_OpeningHours> GetByBusinessAndDayAsync(int businessId, byte dayOfWeek);
        
    }
}
