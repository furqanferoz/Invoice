using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Invoice.Application.UseCases.Auth;

namespace Invoice.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly LoginUseCase _loginUseCase;

        public AuthController(LoginUseCase loginUseCase)
        {
            _loginUseCase = loginUseCase;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var response = await _loginUseCase.ExecuteAsync(request);

            if (response.Success)
            {
                return Ok(response);
            }

            return Unauthorized(response);
        }
    }
}
