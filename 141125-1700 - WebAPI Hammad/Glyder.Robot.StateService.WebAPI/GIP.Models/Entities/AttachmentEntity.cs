#nullable enable
namespace GIP.Core.DataModels.Entities
{
    public class AttachmentEntity
    {
        public int Id { get; set; }
        public int EmailId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty; // Local URL
        public int Size { get; set; }
        public virtual EmailEntity? Email { get; set; }
    }
}
