using JobPortal_WebAPI.DTOs;

namespace JobPortal_WebAPI.Services
{
    public interface IUserService
    {
        Task<GetUserDto> CreateUserAsync(CreateUserDto dto);
    }
}
