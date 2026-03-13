using System.Threading.Tasks;
using Invoice.Application.Interfaces;

namespace Invoice.Application.UseCases.Auth
{
    public class LoginRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class LoginResponse
    {
        public bool Success { get; set; }
        public string Token { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }

    public class LoginUseCase
    {
        private readonly IIdentityService _identityService;
        private readonly ITokenService _tokenService;

        public LoginUseCase(IIdentityService identityService, ITokenService tokenService)
        {
            _identityService = identityService;
            _tokenService = tokenService;
        }

        public async Task<LoginResponse> ExecuteAsync(LoginRequest request)
        {
            var authResult = await _identityService.CheckPasswordAndGetRolesAsync(request.Username, request.Password);

            if (!authResult.Result)
            {
                return new LoginResponse { Success = false, Message = "Invalid username or password" };
            }

            var token = _tokenService.GenerateToken(authResult.UserId, request.Username, authResult.Roles);

            return new LoginResponse
            {
                Success = true,
                Token = token,
                Message = "Login successful"
            };
        }
    }
}
