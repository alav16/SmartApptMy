using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data.SmartApptMy.SQL.Models;

namespace Data.SmartApptMy.SQL.Services
{
    public interface IHolidayRepository : ICrudRepository<data_Holiday>
    {
        Task<IEnumerable<data_Holiday>> GetHolidaysByDateRangeAsync
            (int businessId, DateOnly startDate, DateOnly endDate);
    }
}
