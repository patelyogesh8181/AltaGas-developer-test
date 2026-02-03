using AltaGas_developer_test.Domain.Entities;
using AltaGas_developer_test.Infrastructure.Repositories.Implementations;
using AltaGas_developer_test.Infrastructure.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AltaGas_developer_test.Application.Services
{
    public class TripServices
    {
        public TripServices(
            ITripRepository tripRepository,
            ILogger<TripServices> logger)
        {
            // TODO: Binding repository and logger in constructor
        }

        public async Task<List<Trip>> uploadFileProcess(IFormFile file)
        {
            try
            {
                // TODO: process file to generate equipment events and trips
                var trips = new List<Trip>();
                return trips;
            }
            catch (InvalidOperationException ex)
            {
                // TODO: Throw error for invalid file format
                throw;
            }
            catch (Exception ex)
            {
                // TODO: Throw error for unexpected errors
                throw;
            }

        }
    }
}
