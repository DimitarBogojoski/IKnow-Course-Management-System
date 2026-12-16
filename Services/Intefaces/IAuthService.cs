using Iknow_Project.Models;

namespace Iknow_Project.Services;

public interface IAuthService
{
	Task<User?> ValidateAsync(string email, string password);

	Task<User?> RegisterAsync(string email, string password, string fullName,string role);
}
