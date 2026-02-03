using AltaGas_developer_test.Application.Common;
using AltaGas_developer_test.Application.Interfaces;
using AltaGas_developer_test.Domain.Entities;
using AltaGas_developer_test.Infrastructure.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AltaGas_developer_test.API.Controllers
{
    /// <summary>
    /// API controller for managing trip data and processing trip events.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class TripController : Controller
    {
        public TripController(
            ITripRepository tripRepository,
            ITripServices tripServices,
            ILogger<TripController> logger)
        {
            // TODO: Binding repository, services and logger in constructor
        }

        /// <summary>
        /// Uploads and processes a CSV file containing equipment events.
        /// </summary>
        /// <param name="file">CSV file with equipment events.</param>
        /// <returns>Processing result with created trips.</returns>
        [HttpPost("upload-events")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<FileProcessingResult>> UploadEvents([FromForm] IFormFile? file)
        {
            try
            {
                // TODO: sends the file to the application layer for processing
                return Ok(new FileProcessingResult
                {
                    Message = $"Events processed successfully trip(s) created.",
                });
            }
            catch (InvalidOperationException ex)
            {
                // TODO: Throw error invalid CSV format
                return BadRequest(new { error = "Invalid CSV format: " + ex.Message });
            }
            catch (Exception ex)
            {
                // TODO: Throw error for unexpected errors
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { error = ex.Message });
            }
        }

        /// <summary>
        /// Retrieves all Trips.
        /// </summary>
        /// <returns>List of Trips.</returns>
        [HttpGet("all")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<Trip>>> GetTrips()
        {
            try
            {
                // TODO: Fetch all trips from the application layer
                return Ok();
            }
            catch (InvalidOperationException ex)
            {
                // TODO: Throw error fetching trips
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                // TODO: Throw error for unexpected errors
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { error = ex.Message });
            }
        }
    }
}
