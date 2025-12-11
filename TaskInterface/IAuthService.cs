using TaskEntidades;

namespace TaskInterface
{
    public interface IAuthService
    { 
        Task<string?> AuthenticateAsync(LoginDto login);
    }
}
