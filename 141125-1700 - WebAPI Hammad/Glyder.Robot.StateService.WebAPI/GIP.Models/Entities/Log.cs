using System;

namespace GIP.Core.DataModels.Entities
{
    public class Log : IEntity
    {
        public int Id { get; set; }
        public string LogLevel { get; set; }
        public string CategoryName { get; set; }
        public string Message { get; set; }
        public string User { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
