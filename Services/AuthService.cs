using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace BookTrack.Services
{
    public class LoginRequest
    {
        public string? Username { get; set; }
        public string? Password { get; set; }
    }

    public class AuthService
    {
        private readonly HttpClient _http;
        private readonly CustomAuthStateProvider _authStateProvider;

        public AuthService(HttpClient http, CustomAuthStateProvider authStateProvider)
        {
            _http = http;
            _authStateProvider = authStateProvider;
        }

        public async Task<bool> LoginAsync(LoginRequest request)
        {
            // Ejemplo: llamada a API real
            // var resp = await _http.PostAsJsonAsync("api/auth/login", request);
            // if (!resp.IsSuccessStatusCode) return false;
            // var result = await resp.Content.ReadFromJsonAsync<LoginResultDto>();
            // await _authStateProvider.MarkUserAsAuthenticated(result.UserName);

            // Simulación local - sustituir por validación real
            if (request.Username == "admin" && request.Password == "123")
            {
                await _authStateProvider.MarkUserAsAuthenticated(request.Username!);
                return true;
            }

            return false;
        }

        public Task LogoutAsync()
        {
            return _authStateProvider.MarkUserAsLoggedOut();
        }
    }
}
