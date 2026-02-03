using AltaGas_developer_test.Domain.Entities;
using AltaGas_developer_test.Infrastructure.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AltaGas_developer_test.API.Controllers
{
    /// <summary>
    /// API controller for managing equipment data and processing Equipment events.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class EquipmentEventController : ControllerBase
    {
        private readonly IEquipmentEventRepository _equipmentEventRepository;
        private readonly ILogger<EquipmentEventController> _logger;
        public EquipmentEventController(
            IEquipmentEventRepository equipmentEventRepository,
            ILogger<EquipmentEventController> logger)
        {
            // TODO: Binding repository and logger in constructor
        }

        /// <summary>
        /// Retrieves Equipment events based on equipmentId.
        /// </summary>
        [HttpGet("{equipmentId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<EquipmentEvent>>> GetEquipments(string equipmentId)
        {
            try
            {
                // TODO: Fetching all Equipment events
                return Ok();
            }
            catch (Exception ex)
            {
                // TODO: Throw error for fetching all Equipment events
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { error = ex.Message });
            }
        }
    }
}
