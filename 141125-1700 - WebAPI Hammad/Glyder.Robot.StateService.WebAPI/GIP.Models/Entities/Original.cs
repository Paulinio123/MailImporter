namespace GIP.Core.DataModels.Entities
{
    public class Original : IEntity
    {
        public int Id { get; set; }
        public int TaskId { get; set; }
        public byte[] Pdf { get; set; }
    }
}
