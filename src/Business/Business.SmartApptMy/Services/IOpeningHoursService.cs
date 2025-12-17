using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessLogic.SmartApptMy.Models;
//using Data.SmartApptMy.SQL.Models;

namespace BusinessLogic.SmartApptMy.Services
{
    public interface IOpeningHoursService : ICrudService<business_OpeningHours>
    {
        Task<ApiResponse<business_OpeningHours?>> GetByBusinessAndDayAsync(int businessId, byte dayOfWeek);
    }
}
