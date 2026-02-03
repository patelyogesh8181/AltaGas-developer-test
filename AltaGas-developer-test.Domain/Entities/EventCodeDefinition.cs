using System.ComponentModel.DataAnnotations;

namespace AltaGas_developer_test.Domain.Entities
{
    public class EventCodeDefinition
    {
        [Key]
        public int Id { get; set; } 
        public required string EventCode { get; set; }
        public required string EventDescription { get; set; }
        public required string LongDescription { get; set; }   
    }
}
