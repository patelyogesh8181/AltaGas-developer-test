using AltaGas_developer_test.Domain.Entities;
using AltaGas_developer_test.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AltaGas_developer_test.Infrastructure.Repositories.Interfaces
{
    public class EquipmentEventRepository : IEquipmentEventRepository
    {
        private readonly AppDbContext _context;

        public EquipmentEventRepository(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <summary>
        /// Retrieves all equipment events for the specified equipment ordered by event time (ascending).
        /// </summary>
        public async Task<List<EquipmentEvent>> GetAsync(string equipmentId)
        {
            return await _context.EquipmentEvents
                .Include(e => e.City)
                .Where(e => e.EquipmentId == equipmentId)
                .OrderBy(e => e.EventTime)
                .AsNoTracking()
                .ToListAsync();
        }

        /// <summary>
        /// Adds multiple EquipmentEvent and saves changes to the database.
        /// </summary>
        public async Task AddAsync(List<EquipmentEvent> equipmentEvents)
        {
            await _context.EquipmentEvents.AddRangeAsync(equipmentEvents);
            await _context.SaveChangesAsync();
        }
    }
}
