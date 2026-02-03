using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AltaGas_developer_test.Domain.Entities
{
    public class Trip
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string EquipmentId { get; set; } = string.Empty;
        public int OriginCityId { get; set; }

        [ForeignKey(nameof(OriginCityId))]
        public CanadianCity OriginCity { get; set; } = null!;
        public int? DestinationCityId { get; set; }

        [ForeignKey(nameof(DestinationCityId))]
        public CanadianCity? DestinationCity { get; set; }
        public DateTime StartUtc { get; set; }
        public DateTime EndUtc { get; set; }
        public double TotalTripHours { get; set; }
    }
}
