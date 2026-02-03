using System.ComponentModel.DataAnnotations;

namespace AltaGas_developer_test.Domain.Entities
{
    public class CanadianCity
    {
        [Key]
        public int Id { get; set; }
        public required string CityName { get; set; }
        public required string TimeZone { get; set; }
    }
}
