using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessLogic.SmartApptMy.Models;
using Data.SmartApptMy.SQL.Models;


namespace BusinessLogic.SmartApptMy.Services
{
    public interface IHolidayService : ICrudService<business_Holiday>
    {
        Task<ApiResponse<IEnumerable<business_Holiday>>> GetHolidaysByDateRangeAsync
            (int businessId, DateOnly startDate, DateOnly endDate);
    }
}
