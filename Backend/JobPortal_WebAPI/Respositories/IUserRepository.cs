using JobPortal_WebAPI.Models;

namespace JobPortal_WebAPI.Respositories
{
    public interface IUserRepository
    {
        Task<bool> CheckEmailExists(string email);
        Task<bool> CheckUsernameExists(string userName);
        Task SaveUserAsync(User user);
    }
}
