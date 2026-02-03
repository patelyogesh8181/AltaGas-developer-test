using AltaGas_developer_test.Domain.Entities;

namespace AltaGas_developer_test.Infrastructure.Repositories.Interfaces
{
    public interface IEquipmentEventRepository
    {
        Task<List<EquipmentEvent>> GetAsync(string equipmentId);

        Task AddAsync(List<EquipmentEvent> equipmentEvents);
    }
}
