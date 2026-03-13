using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;

namespace Invoice.UI.Services
{
    public class AuthService : IAuthService
    {
        private readonly HttpClient _httpClient;
        private readonly ILocalStorageService _localStorage;
        private readonly AuthenticationStateProvider _authStateProvider;

        public AuthService(HttpClient httpClient, ILocalStorageService localStorage, AuthenticationStateProvider authStateProvider)
        {
            _httpClient = httpClient;
            _localStorage = localStorage;
            _authStateProvider = authStateProvider;
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            var result = await _httpClient.PostAsJsonAsync("api/Auth/login", request);
            
            var options = new System.Text.Json.JsonSerializerOptions 
            { 
                PropertyNameCaseInsensitive = true 
            };

            if (result.IsSuccessStatusCode)
            {
                var response = await result.Content.ReadFromJsonAsync<LoginResponse>(options);
                if (response != null && response.Success)
                {
                    await _localStorage.SetItemAsync("authToken", response.Token);
                    ((Providers.CustomAuthStateProvider)_authStateProvider).MarkUserAsAuthenticated(response.Token);
                    _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", response.Token);
                    return response;
                }
            }

            try 
            {
                var errorResponse = await result.Content.ReadFromJsonAsync<LoginResponse>(options);
                return errorResponse ?? new LoginResponse { Success = false, Message = "An unknown error occurred." };
            }
            catch
            {
                return new LoginResponse { Success = false, Message = "An unexpected server error occurred." };
            }
        }

        public async Task LogoutAsync()
        {
            await _localStorage.RemoveItemAsync("authToken");
            ((Providers.CustomAuthStateProvider)_authStateProvider).MarkUserAsLoggedOut();
            _httpClient.DefaultRequestHeaders.Authorization = null;
        }
    }
}
