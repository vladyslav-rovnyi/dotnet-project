using ManaStorm.Models;

public interface IAuthService
{
    Task<AuthResult> Login(string username, string password);
    Task<AuthResult> Register(string username, string email, string password);
    Task Logout();
}