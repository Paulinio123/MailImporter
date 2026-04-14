using GIP.Core.DataModels.Enums;

namespace GIP.Core.DataModels.Entities
{
    public class User : IEntity
    {
        public int Id { get; set; }
        public UserType UserType { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public byte[] PasswordHash { get; set; }
        public byte[] PasswordSalt { get; set; }
        public bool Disabled { get; set; }
    }
}
