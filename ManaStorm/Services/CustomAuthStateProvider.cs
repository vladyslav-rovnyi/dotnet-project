using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using System.IdentityModel.Tokens.Jwt;

namespace ManaStorm.Services
{
    public class CustomAuthStateProvider : AuthenticationStateProvider
    {
        private readonly ILocalStorageService _localStorage;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly JwtSecurityTokenHandler _tokenHandler = new();
        private static readonly AuthenticationState AnonymousState = new(new ClaimsPrincipal(new ClaimsIdentity()));

        public CustomAuthStateProvider(ILocalStorageService localStorage, IHttpContextAccessor httpContextAccessor)
        {
            _localStorage = localStorage;
            _httpContextAccessor = httpContextAccessor;
        }

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            try
            {
                if (_httpContextAccessor.HttpContext != null)
                {
                    ClaimsPrincipal user = _httpContextAccessor.HttpContext.User;
                    if (user.Identity != null && user.Identity.IsAuthenticated)
                    {
                        return new AuthenticationState(user);
                    }
                }

                string token = await _localStorage.GetItemAsStringAsync("authToken");
                ClaimsIdentity identity = new ClaimsIdentity();

                if (!string.IsNullOrEmpty(token))
                {
                    try
                    {
                        string expiration = await _localStorage.GetItemAsStringAsync("authTokenExpiration");
                        if (!string.IsNullOrEmpty(expiration) &&
                            DateTime.TryParse(expiration, out DateTime expirationDate) &&
                            expirationDate > DateTime.Now)
                        {
                            JwtSecurityToken tokenData = _tokenHandler.ReadJwtToken(token);
                            identity = new ClaimsIdentity(tokenData.Claims, "jwt");
                        }
                        else
                        {
                            await _localStorage.RemoveItemAsync("authToken");
                            await _localStorage.RemoveItemAsync("authTokenExpiration");
                        }
                    }
                    catch
                    {
                        await _localStorage.RemoveItemAsync("authToken");
                        await _localStorage.RemoveItemAsync("authTokenExpiration");
                    }
                }

                ClaimsPrincipal tokenUser = new ClaimsPrincipal(identity);
                return new AuthenticationState(tokenUser);
            }
            catch (InvalidOperationException)
            {
                return AnonymousState;
            }
        }

        public async Task NotifyUserAuthentication(string token)
        {
            JwtSecurityToken tokenData = _tokenHandler.ReadJwtToken(token);
            ClaimsIdentity identity = new ClaimsIdentity(tokenData.Claims, "jwt");
            ClaimsPrincipal user = new ClaimsPrincipal(identity);

            await _localStorage.SetItemAsStringAsync("authToken", token);

            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(user)));
        }

        public async Task NotifyUserLogout()
        {
            await _localStorage.RemoveItemAsync("authToken");
            await _localStorage.RemoveItemAsync("authTokenExpiration");

            ClaimsIdentity identity = new ClaimsIdentity();
            ClaimsPrincipal user = new ClaimsPrincipal(identity);

            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(user)));
        }
    }
}
