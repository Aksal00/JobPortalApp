using JobPortal_WebAPI.DTOs;
using JobPortal_WebAPI.Models;

namespace JobPortal_WebAPI.Services
{
    public interface IUserMapperService
    {

       GetUserDto ToGetUserDto(User user);
       List<GetUserDto> ToListDto(List<User> userlist);
    }
}
