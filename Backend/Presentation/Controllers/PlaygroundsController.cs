using Application.DataTransferObjects.Playground;
using Application.ServiceInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlaygroundsController : ControllerBase
    {
        private readonly IServiceManager _serviceManager;

        public PlaygroundsController(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPlaygrounds()
        {
            var playgrounds = await _serviceManager.Playground.GetAllPlaygroundAsync(trackChanges: false);
            if(playgrounds is null || !playgrounds.Any())
            {
                return NotFound("No playgrounds found.");
            }
            return Ok(playgrounds);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPlaygroundById(int id)
        {
            var playground = await _serviceManager.Playground.GetPlaygroundByIdAsync(id, trackChanges: false);

            if(playground is null)
            {
                return NotFound($"Playground with id {id} not found.");
            }
            return Ok(playground);
        }

        [HttpGet("owners/{ownerId}")]
        public async Task<IActionResult> GetPlaygroundsByOwner(string ownerId)
        {
            var playgrounds = await _serviceManager.Playground.GetPlaygroundsByOwnerAsync(ownerId, trackChanges: false);

            if(playgrounds is null)
            {
                return NotFound($"No playgrounds found for owner with id {ownerId}.");
            }
            return Ok(playgrounds);
        }

        [HttpPost]
        [Authorize(Roles = "Owner,Admin")]
        public async Task<IActionResult> CreatePlayground([FromForm] CreatePlaygroundDto createPlayground)
        {

            var playgroundResponse = await _serviceManager.Playground.CreatePlaygroundAsync(createPlayground);
            if(!playgroundResponse.Success)
            {
                return BadRequest(playgroundResponse.Message);
            }
            // I need to return the created playground with its ID, so I will fetch it again
            return Created($"api/playgrounds",createPlayground);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Owner,Admin")]
        public async Task<IActionResult> DeletePlayground(int id)
        {
            var result = await _serviceManager.Playground.DeletePlaygroundAsync(id, trackChanges: false);
            if (!result.Success)
            {
                return NotFound(result.Message);
            }
            return NoContent();
        }

        [Authorize(Roles = "Owner,Admin")]
        public async Task<IActionResult> UpdatePlayground([FromBody] UpdatePlaygroundDto updatePlayground)
        {
            var result = await _serviceManager.Playground.UpdatePlaygroundAsync(updatePlayground, trackChanges: true);
            if (!result.Success)
            {
                return NotFound(result.Message);
            }
            return NoContent();
        }
    }
}
