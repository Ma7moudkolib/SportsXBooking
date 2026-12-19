using Application.DataTransferObjects.User;
using Application.ServiceInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IServiceManager _serviceManager;
        public UsersController(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _serviceManager.User.GetUsersAsync(trackChanges: false);
            return Ok(users);
        }
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteUser(string UserId)
        {
            var result = await _serviceManager.User.DeleteUserAsync(UserId, trackChanges: false);
            return Ok(result);
        }
        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateUser(string UserId, [FromBody] UpdateUserDto updateUser)
        {
            var result = await _serviceManager.User.UpdateUserAsync(UserId, updateUser, true);
            return Ok(result);
        }


    }
}
