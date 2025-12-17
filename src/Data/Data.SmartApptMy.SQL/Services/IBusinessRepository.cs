using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data.SmartApptMy.SQL.Models;

namespace Data.SmartApptMy.SQL.Services
{
    public interface IBusinessRepository
    {
        Task<IEnumerable<data_BusinessEntity>> GetAllAsync();
        Task<data_BusinessEntity?> GetByIdAsync(int id);

        Task<int> CreateAsync(data_BusinessEntity data_BusinessEntity);

        Task<data_BusinessEntity> UpdateAsync(data_BusinessEntity data_BusinessEntity);

        Task<bool> DeleteAsync(int id);
    }
}
