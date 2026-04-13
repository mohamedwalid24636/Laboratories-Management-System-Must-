using Application.DTOs.User;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.APi.Controllers
{
    /// <summary>
    /// Manages Authentication, User Registration, and Token generation
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        /// <summary>
        /// Authenticates a user and returns a JWT along with a Refresh Token.
        /// </summary>
        /// <param name="dto">Login credentials</param>
        /// <returns>Access token and Refresh token</returns>
        /// <response code="200">Returns the JWT tokens</response>
        /// <response code="401">If the credentials are invalid or if student email is unverified</response>
        [HttpPost("login")]
        [ProducesResponseType(typeof(TokenResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var result = await _authService.LoginAsync(dto);
            if (result == null)
                return Unauthorized(new { message = "Invalid email, username, or password." });

            return Ok(result);
        }

        /// <summary>
        /// Registers a new user and sends a verification OTP to their email.
        /// The role is assigned automatically: if the first email character is a number, role is Student; otherwise Instructor.
        /// </summary>
        /// <param name="dto">Registration details</param>
        /// <response code="200">OTP sent to email</response>
        /// <response code="400">If registration fails or the email is already in use and verified</response>
        [HttpPost("register")]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            var success = await _authService.RegisterAsync(dto);
            if (!success)
                return BadRequest(new { message = "User could not be registered. Email might be invalid or already in use and verified." });

            return Ok(new { message = "Registration initiated. Verification OTP sent to email." });
        }

        /// <summary>
        /// Verifies a student's OTP to activate their account.
        /// </summary>
        /// <param name="dto">Email and OTP details</param>
        /// <response code="200">Successfully verified</response>
        /// <response code="400">If the OTP is invalid or expired</response>
        [HttpPost("verify-otp")]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> VerifyStudentOtp([FromBody] VerifyOtpDto dto)
        {
            var success = await _authService.VerifyStudentOtpAsync(dto);
            if (!success)
                return BadRequest(new { message = "Invalid or expired OTP, or email does not exist/already verified." });

            return Ok(new { message = "Email verified successfully. Welcome email sent." });
        }

        /// <summary>
        /// Administrator endpoint to create a new Instructor and send them a setup link.
        /// </summary>
        /// <param name="dto">Instructor details</param>
        /// <response code="200">Instructor created successfully</response>
        /// <response code="400">If the instructor could not be created</response>
        /// <response code="401">Unauthorized - Missing or invalid token</response>
        /// <response code="403">Forbidden - Not an Admin or SuperAdmin</response>
        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpPost("create-instructor")]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> CreateInstructor([FromBody] CreateInstructorDto dto)
        {
            var success = await _authService.CreateInstructorAsync(dto);
            if (!success)
                return BadRequest(new { message = "Instructor could not be created. Email might be in use." });

            return Ok(new { message = "Instructor created. Setup email sent." });
        }

        /// <summary>
        /// Sets a password for a new Instructor using the token sent to their email.
        /// </summary>
        /// <param name="dto">Token, Email, and new Password</param>
        /// <response code="200">Password configured successfully</response>
        /// <response code="400">If the token is invalid or expired</response>
        [HttpPost("set-password")]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> SetInstructorPassword([FromBody] SetPasswordDto dto)
        {
            var success = await _authService.SetInstructorPasswordAsync(dto);
            if (!success)
                return BadRequest(new { message = "Invalid or expired token." });

            return Ok(new { message = "Password updated successfully." });
        }

        /// <summary>
        /// Refreshes the JWT Access token using a valid Refresh Token.
        /// </summary>
        /// <param name="dto">Current access and refresh token</param>
        /// <returns>New Access token and Refresh token pair</returns>
        /// <response code="200">Returns the new tokens</response>
        /// <response code="401">If the tokens are invalid</response>
        [HttpPost("refresh-token")]
        [ProducesResponseType(typeof(TokenResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenDto dto)
        {
            var result = await _authService.RefreshTokenAsync(dto);
            if (result == null)
                return Unauthorized(new { message = "Invalid tokens." });

            return Ok(result);
        }

        /// <summary>
        /// Revokes an active Refresh Token
        /// </summary>
        /// <param name="token">The specific refresh token to revoke</param>
        /// <response code="200">Successfully revoked</response>
        /// <response code="400">If the token is invalid or not found</response>
        /// <response code="401">Unauthorized</response>
        [Authorize]
        [HttpPost("revoke-token")]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> RevokeToken([FromBody] string token)
        {
            var success = await _authService.RevokeRefreshTokenAsync(token);
            if (!success)
                return BadRequest(new { message = "Token not found." });

            return Ok(new { message = "Token revoked successfully." });
        }
    }
}