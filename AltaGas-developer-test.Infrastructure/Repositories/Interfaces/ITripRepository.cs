using AltaGas_developer_test.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AltaGas_developer_test.Infrastructure.Repositories.Interfaces
{
    public interface ITripRepository
    {
        Task<List<Trip>> GetAllAsync();
        Task AddAsync(List<Trip> trips);
    }
}
