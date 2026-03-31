using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tinkering.Domain.Models;

namespace Tinkering.Infrastructure.Repositories
{
    public class LocationRepository : ILocationRepository
    {
        private readonly ApplicationContextDB _dbContext;
        private readonly DbSet<Mst_Province> _province;
        private readonly DbSet<Mst_Ward> _ward;

        public LocationRepository(ApplicationContextDB dbContext)
        {
            _dbContext = dbContext;
            _province = _dbContext.Set<Mst_Province>();
            _ward = _dbContext.Set<Mst_Ward>();
        }
        public async Task<List<Mst_Province?>> GetAllProvinceAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                return await _province.Where(x => x.FlagActive).ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Mst_Province.", ex);
            }
        }

        public async Task<List<Mst_Ward?>?> GetAllWardByIdAsync(object id, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _ward.Where(x => x.FlagActive && x.ProvinceCode == id).ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Mst_Ward.", ex);
            }
        }
    }
}
