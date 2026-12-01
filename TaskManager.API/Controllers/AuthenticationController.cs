using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.Authentication;

namespace TaskManager.API.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {

        private readonly IAuthenticationService _authenticationService;
        public AuthenticationController(IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken cancellationToken)
        {
            var result = await _authenticationService.RegisterAsync(request, cancellationToken);

            if (!result.Succeeded)
            {
                return BadRequest(new
                {
                    errors = result.Errors
                });
            }

            return Ok(new
            {
                message = "Registration successful.",
                userId = result.UserId
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
        {
            var result = await _authenticationService.LoginAsync(
                request,
                cancellationToken
            );

            if (!result.Succeeded)
            {
                return Unauthorized(new
                {
                    errors = result.Errors
                });
            }

            return Ok(new
            {
                message = "Login successful.",
                userId = result.UserId,
                accessToken = result.Token
            });
        }
    }
}
