using GIP.Core.DataModels.Enums;

namespace GIP.Core.ViewModels.Dto
{
    public class UserDto
    {
        public int Id { get; set; }
        public UserType UserType { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
