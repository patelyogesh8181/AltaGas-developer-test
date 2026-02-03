using AltaGas_developer_test.Domain.Entities;
using Microsoft.AspNetCore.Http;

namespace AltaGas_developer_test.Application.Interfaces
{
    public interface ITripServices
    {
        Task<List<Trip>> uploadFileProcess(IFormFile file);
    }
}
