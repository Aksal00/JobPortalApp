using JobPortal_WebAPI.DTOs;
using JobPortal_WebAPI.Models;

namespace JobPortal_WebAPI.Services
{
    public class UserMapperService: IUserMapperService
    {
        // Map single user to UserDto
        public GetUserDto ToGetUserDto(User user)
        {
            return new GetUserDto()
            {
                Id = user.Id,
                UserName = user.UserName!,
                Email = user.Email!,
                RoleId = user.RoleId,
            };
        }

        public List<GetUserDto> ToListDto(List<User> userlist)
        {
            return userlist.Select(x => ToGetUserDto(x)).ToList();
        }
    }
}
