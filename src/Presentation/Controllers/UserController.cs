using Microsoft.AspNetCore.Mvc;
using Services.Abstractions;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController(IStudentService _StudentService) : ControllerBase
    {
        // GET: api/user
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _StudentService.GetAllAsync();
            return Ok(users);
        }

        // GET: api/user/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _StudentService.GetByIdAsync(id);

            if (user is null)
                return NotFound();

            return Ok(user);
        }

        // POST: api/user
        [HttpPost]
        public async Task<IActionResult> Create(UserCreateDto createDto)
        {
            var dto = new UserDto
            {
                Name = createDto.Name,
                Email = createDto.Email,
                Role = createDto.Role
            };

            var result = await _StudentService.AddAsync(dto);

            if (result > 0)
                return Ok("User Created Successfully");

            return BadRequest("Failed to create user");
        }

        // PUT: api/user
        [HttpPut]
        public async Task<IActionResult> Update(UserUpdateDto updateDto)
        {
            var dto = new UserDto
            {
                Id = updateDto.Id,
                Name = updateDto.Name,
                Email = updateDto.Email,
                Role = updateDto.Role
            };

            var result = await _StudentService.UpdateAsync(dto);

            if (result > 0)
                return Ok("User Updated Successfully");

            return BadRequest("Failed to update user");
        }

        // DELETE: api/user/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _StudentService.DeleteAsync(id);

            if (result)
                return Ok("User Deleted Successfully");

            return BadRequest("Failed to delete user");
        }
    }
}

