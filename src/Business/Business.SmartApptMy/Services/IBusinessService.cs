using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessLogic.SmartApptMy.Models;

namespace BusinessLogic.SmartApptMy.Services
{
    public interface IBusinessService
    {
      
        Task<ApiResponse<IEnumerable<business_BusinessEntity>>> GetAllAsync();
        Task<ApiResponse<business_BusinessEntity?>> GetByIdAsync(int id);
        Task<ApiResponse<int>> CreateAsync(business_BusinessEntity business_BusinessEntity);
        Task<ApiResponse<business_BusinessEntity>> UpdateAsync(business_BusinessEntity business_BusinessEntity);
        Task<ApiResponse<bool>> DeleteAsync(int id);

        
    }
}
