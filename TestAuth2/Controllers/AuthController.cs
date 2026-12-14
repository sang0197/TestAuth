using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TestAuth2.DTOs.Auth;
using TestAuth2.Services;

namespace TestAuth2.Controllers
{
    /// <summary>
    /// Authentication controller
    /// </summary>
    [Tags("Authentication")]
    [ApiVersion("1")]
    [ApiVersion("2")]
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        /// <summary>
        /// Registers a new user.
        /// </summary>
        /// <remarks>
        /// This endpoint allows a new user to register for an account.
        /// </remarks>
        /// <param name="request">The registration details.</param>
        /// <returns>An HTTP 201 response when registration succeeds, or an HTTP 409 conflict response when the username or email
        /// already exists.</returns>
        /// <response code="201">Registration successful.</response>
        /// <response code="409">Username or email already exists.</response>
        /// <response code="400">Invalid request data.</response>
        
        [HttpPost("register")]
        
        public async Task<IActionResult> Register(
            RegisterRequest request)
        {
            var success = await _authService.RegisterAsync(request);

            if (!success)
            {
                return Conflict(new
                {
                    message = "Username or email already exists."
                });
            }

            return StatusCode(StatusCodes.Status201Created, new
            {
                message = "Registration successful."
            });
        }

        [ApiExplorerSettings(IgnoreApi = true)]
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var result = await _authService.LoginAsync(request);

            if (result is null)
            {
                return Unauthorized(new
                {
                    message = "Invalid login credentials."
                });
            }

            return Ok(result);
        }

        [EndpointName("RefreshAccessToken")]
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh(RefreshRequest request)
        {
            var result =
                await _authService.RefreshAsync(
                    request.RefreshToken);

            if (result == null)
            {
                return Unauthorized(new
                {
                    message = "Invalid or expired refresh token."
                });
            }

            return Ok(result);
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout(RefreshRequest request)
        {
            await _authService.LogoutAsync(request.RefreshToken);
            return NoContent();
        }

        [HttpPost("logout-all")]
        public async Task<IActionResult> LogoutAll()
        {
            var userId = int.Parse(
                User.FindFirst(
                    ClaimTypes.NameIdentifier)!.Value);
            await _authService.LogoutAllAsync(userId);
            return NoContent();
        }

    }
}
