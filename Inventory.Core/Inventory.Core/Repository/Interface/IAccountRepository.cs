using Inventory.Core.Model;

namespace AspDotNetWebApp.Repository.Interface
{
    public interface IAccountRepository
    {
        Task AddUserAsync(User user);
        Task<User?> GetByUserNameAsync(string userName);
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByIdAsync(int id);
    }
}
