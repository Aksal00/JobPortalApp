using JobPortal_WebAPI.DTOs;
using JobPortal_WebAPI.Exceptions;
using JobPortal_WebAPI.Models;
using JobPortal_WebAPI.Respositories;
using Microsoft.AspNetCore.Identity;

namespace JobPortal_WebAPI.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;
        private readonly IPasswordHasher<User> _hasher;
        private readonly ILogger<UserService> _logger;
        private readonly IUserMapperService _mapperService;
        public UserService(IUserRepository repo, IPasswordHasher<User> hasher, ILogger<UserService> logger, IUserMapperService mapperService)
        {
            _repo = repo;
            _hasher = hasher;
            _logger = logger;
            _mapperService = mapperService;
        }

        public async Task<GetUserDto> CreateUserAsync(CreateUserDto dto)
        {
            // Validate input
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "User data cannot be null.");

            if (string.IsNullOrWhiteSpace(dto.Email))
                throw new ArgumentException("Email is required.", nameof(dto.Email));

            if (string.IsNullOrWhiteSpace(dto.UserName))
                throw new ArgumentException("Username is required.", nameof(dto.UserName));

            if (string.IsNullOrWhiteSpace(dto.Password))
                throw new ArgumentException("Password is required.", nameof(dto.Password));

            // Check if email exists
            if (await _repo.CheckEmailExists(dto.Email))
            {
                _logger.LogWarning("Attempted to create user with duplicate email: {Email}", dto.Email);
                throw new DuplicateEmailException(dto.Email);
            }

            // Check if userName exists
            if (await _repo.CheckUsernameExists(dto.UserName))
            {
                _logger.LogWarning("Attempted to create user with duplicate username: {UserName}", dto.UserName);
                throw new DuplicateUsernameException(dto.UserName);
            }

            var user = new User
            {
                Id = Guid.NewGuid(),
                UserName = dto.UserName,
                Email = dto.Email,
                RoleId = dto.RoleId
            };

            // Password Hashing
            user.PasswordHash = _hasher.HashPassword(user, dto.Password);

            await _repo.SaveUserAsync(user);

            _logger.LogInformation("User created successfully: {UserId}, {UserName}", user.Id, user.UserName);

            return _mapperService.ToGetUserDto(user);
        }
    }
}