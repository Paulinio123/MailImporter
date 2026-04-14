namespace GIP.Core.DataModels.Entities
{
    public class Check : IEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool IsAllowedToSubmitConfigRequests { get; set; }
    }
}
