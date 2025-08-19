namespace NetCoreIdentity.Services
{
    public interface IAuthService
    {
        Task<string>RegisterAsync(string username, string email,  string password, string firstName, string lastName);
        Task<string> LoginAsync(String username, string passord);
        Task<string> AddRoleAsync(string username, string role);
        Task LogoutAsync();
    }
}
