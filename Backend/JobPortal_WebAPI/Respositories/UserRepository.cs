using JobPortal_WebAPI.Data;
using JobPortal_WebAPI.Exceptions;
using JobPortal_WebAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace JobPortal_WebAPI.Respositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILogger<IUserRepository> _logger;

        public UserRepository(ApplicationDbContext db, ILogger<UserRepository> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<bool> CheckEmailExists(string email)
        {
            try{
                return await _db.Users.AnyAsync(u => u.Email == email);
            }
            catch(Exception ex) {
                _logger.LogError(ex, "Error checking if email exists: {Email}", email);
                throw new DatabaseException("Failed to check email existence.", ex);
            }
            
        }

        public async Task<bool> CheckUsernameExists(string userName)
        {
            try
            {
                return await _db.Users.AnyAsync(u => u.UserName == userName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking if username exists: {UserName}", userName);
                throw new DatabaseException("Failed to check username existence.", ex);
            }
        }

        public async Task SaveUserAsync(User user)
        {
            try
            {
                _db.Users.Add(user);
                await _db.SaveChangesAsync();
                _logger.LogInformation("User created successfully: {UserId}", user.Id);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database error while saving user: {UserId}", user.Id);
                throw new DatabaseException("Failed to save user to database.", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while saving user: {UserId}", user.Id);
                throw new DatabaseException("An unexpected error occurred while saving user.", ex);
            }
        }
    }
}
