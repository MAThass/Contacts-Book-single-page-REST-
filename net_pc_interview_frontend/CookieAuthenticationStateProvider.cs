using System.Net.Http.Json;
using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace net_pc_interview_frontend; 

// Custom authentication state provider for cookie-based sessions
// Called by Blazor whenever any AuthorizeView or [Authorize] needs to know the current user
public class CookieAuthenticationStateProvider : AuthenticationStateProvider
{
    private readonly HttpClient _httpClient;
    // Reusable anonymous state returned when the user is not logged in
    private readonly AuthenticationState _anonymous;

    public CookieAuthenticationStateProvider(HttpClient httpClient)
    {
        _httpClient = httpClient;
        // Definiujemy tożsamość anonimową (niezalogowany użytkownik)
        _anonymous = new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
    }
    
    // Called automatically by Blazor to determine the current authentication state
    // Asks the backend whether the session cookie is valid
    // Returns authenticated state with email claim if valid, anonymous state otherwise

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        try
        {
            var userDto = await _httpClient.GetFromJsonAsync<UserResponseDto>("api/auth/current-user");

            if (userDto == null || !userDto.IsAuthenticated)
            {
                return _anonymous;
            }

            // "CookieAuth" authenticationType is required - without it
            // IsAuthenticated returns false even with claims present
            var identity = new ClaimsIdentity(new[] 
            { 
                new Claim(ClaimTypes.Name, userDto.Email) 
            }, "CookieAuth"); 

            var user = new ClaimsPrincipal(identity);
            return new AuthenticationState(user);
        }
        catch (Exception ex)
        {
            // Any error (401, network failure) means we treat the user as anonymous
            return _anonymous;
        }
    }

    // Called manually by Login.razor after a successful login
    // Immediately updates all AuthorizeView components without a page reload
    public void NotifyUserLogin(string email)
    {
        var identity = new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, email) }, "CookieAuth");
        var user = new ClaimsPrincipal(identity);
        var state = Task.FromResult(new AuthenticationState(user));
        
        NotifyAuthenticationStateChanged(state);
    }

    // Called manually by MainLayout.razor after logout
    // Immediately updates all AuthorizeView components without a page reload
    public void NotifyUserLogout()
    {
        var state = Task.FromResult(_anonymous);
        NotifyAuthenticationStateChanged(state);
    }
}

// DTO matching the response body of GET /api/auth/current-user
public class UserResponseDto
{
    public bool IsAuthenticated { get; set; }
    public string Email { get; set; } = string.Empty;
}