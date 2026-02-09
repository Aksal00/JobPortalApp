using JobPortal_WebAPI.Models;

namespace JobPortal_WebAPI.DTOs
{
    public class GetUserDto
    {
        public Guid Id { get; set; }
        public string UserName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public int RoleId { get; set; }
    }
}
