using Application.DTOs.User;
using Application.Interfaces.Repositories;
using Domain.Enums;
using Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.APi.Controllers
{
    /// <summary>
    /// Provides administrative access to user records.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public class UsersController(IUnitOfWork unitOfWork) : ControllerBase
    {
        /// <summary>
        /// Retrieves all users.
        /// </summary>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <response code="200">Returns the list of users</response>
        /// <response code="401">Unauthorized - Missing or invalid token</response>
        /// <response code="403">Forbidden - Not an Admin or SuperAdmin</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<UserDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var users = await unitOfWork.GetRepository<User, int>().GetAllAsync();
            var dto = users.Select(MapToDto);

            return Ok(dto);
        }

        /// <summary>
        /// Retrieves a user by id.
        /// </summary>
        /// <param name="id">User identifier</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <response code="200">Returns the requested user</response>
        /// <response code="401">Unauthorized - Missing or invalid token</response>
        /// <response code="403">Forbidden - Not an Admin or SuperAdmin</response>
        /// <response code="404">If the user is not found</response>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var user = await unitOfWork.GetRepository<User, int>().GetByIdAsync(id);

            if (user is null)
                return NotFound();

            return Ok(MapToDto(user));
        }

        private static UserDto MapToDto(User user)
        {
            return new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                UserName = user.UserName,
                Role = user.Role.ToString()
            };
        }

    }
}