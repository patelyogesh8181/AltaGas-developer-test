using AltaGas_developer_test.Domain.Entities;
using AltaGas_developer_test.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AltaGas_developer_test.Infrastructure.Repositories.Implementations
{
    public class TripRepository
    {
        private readonly AppDbContext _context;

        public TripRepository(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <summary>
        /// Gets all trips with related city data eager-loaded.
        /// </summary>
        /// <returns>List of all trips ordered by start time.</returns>
        public async Task<List<Trip>> GetAllAsync()
        {
            return await _context.Trips
                .Include(t => t.OriginCity)
                .Include(t => t.DestinationCity)
                .OrderBy(t => t.StartUtc)
                .AsNoTracking()
                .ToListAsync();
        }

        /// <summary>
        /// Adds multiple trips and saves changes to the database.
        /// </summary>
        public async Task AddAsync(List<Trip> trips)
        {
            await _context.Trips.AddRangeAsync(trips);
            await _context.SaveChangesAsync();
        }
    }
}
