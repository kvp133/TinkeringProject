using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tinkering.Domain.Models;

namespace Tinkering.Infrastructure.Repositories
{
    public interface ILocationRepository
    {
        Task<List<Mst_Province?>> GetAllProvinceAsync(CancellationToken cancellationToken = default);
        Task<List<Mst_Ward?>?> GetAllWardByIdAsync(object id, CancellationToken cancellationToken = default);
    }
}
