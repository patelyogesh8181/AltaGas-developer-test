using AltaGas_developer_test.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AltaGas_developer_test.Application.Common
{
    public class FileProcessingResult
    {
        public string Message { get; set; } = string.Empty;
        public int TripCount { get; set; }
        public List<Trip> Trips { get; set; } = new();
        public List<EquipmentEvent> EquipmentEvents { get; set; } = new();
    }
}
