namespace GIP.Core.DataModels.Entities
{
    public class ProcessConfiguration : IEntity
    {
        public int Id { get; set; }
        public int ProcessID { get; set; }
        public bool First { get; set; } // First Taskstep for this process
        public int StateID { get; set; }
        public int? StateTrue { get; set; }
        public int? StateFalse { get; set; }
        public bool Enabled { get; set; }
        public string Info { get; set; }
    }
}
