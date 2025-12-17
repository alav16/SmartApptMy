using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessLogic.SmartApptMy.Models;

namespace BusinessLogic.SmartApptMy.Services
{
    public interface ICrudService<TEntity> where TEntity : class
    {
        Task<ApiResponse<IEnumerable<TEntity>>> GetAllAsync(int businessId);

        Task<ApiResponse<TEntity?>> GetByIdAsync(int id);
        Task<ApiResponse<int>> CreateAsync(TEntity entity);
        Task<ApiResponse<TEntity>> UpdateAsync(TEntity entity);
        Task<ApiResponse<bool>> DeleteAsync(int id);
    }
}
