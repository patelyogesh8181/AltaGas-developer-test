using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AltaGas_developer_test.Domain.Entities
{
    public class EquipmentEvent
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string EquipmentId { get; set; } = string.Empty;
        public string EventCode { get; set; } = string.Empty;
        public DateTime EventTime { get; set; }
        public int CityId { get; set; }

        [ForeignKey(nameof(CityId))]
        public CanadianCity City { get; set; } = null!;
    }
}
