namespace Glyder.RobotAPIConnector.Dtos
{
    public class ChangeCreateDto
    {
        public string TableName { get; set; }

        public string KeyColumn { get; set; }

        public string KeyValue { get; set; }

        public string ChangeType { get; set; }

        public string LocalID { get; set; }
    }
}
