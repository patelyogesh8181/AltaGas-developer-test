using AltaGas_developer_test.Domain.Entities;
using AltaGas_developer_test.Infrastructure.Persistence;
using AltaGas_developer_test.Infrastructure.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AltaGas_developer_test.Infrastructure.Repositories.Implementations
{
    public class CanadianCityRepository : ICanadianCityRepository
    {
        private readonly AppDbContext _context;

        public CanadianCityRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CanadianCity>> GetAllAsync()
        {
            return await _context.CanadianCities.AsNoTracking().ToListAsync();
        }
    }
}
