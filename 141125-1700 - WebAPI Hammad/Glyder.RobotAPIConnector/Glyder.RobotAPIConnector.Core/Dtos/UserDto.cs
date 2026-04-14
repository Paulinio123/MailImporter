using Glyder.RobotAPIConnector.Enums;

namespace Glyder.RobotAPIConnector.Dtos
{
    public class UserDto
    {
        public int id { get; set; }
        public bool isAdmin { get; set; }
        public UserType userType { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string username { get; set; }
        public string password { get; set; }
    }
}
