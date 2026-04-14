using System;

namespace GIP.Core.DataModels.Entities
{
    public class TaskTrail : IEntity, ITenantEntity
    {
        public int Id { get; set; }
        public int TaskID { get; set; }
        public int StateID { get; set; }
        public DateTime? StartDateTime { get; set; } = null;
        public DateTime? EndDateTime { get; set; } = null;
        public bool Done { get; set; } = false;
        public bool Success { get; set; } = false;
        public int Retries { get; set; } = 0;
        public bool Disabled { get; set; } = false;
        public DateTime? DisableDateTime { get; set; } = null;
        public string Info { get; set; }
        public Boolean Imported { get; set; } = false;
        public int UserId { get; set; }
    }
}
