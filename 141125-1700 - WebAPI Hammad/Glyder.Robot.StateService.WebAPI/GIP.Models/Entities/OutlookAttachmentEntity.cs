using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GIP.Core.DataModels.Entities
{
    public class OutlookAttachmentEntity
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string ContentType { get; set; } = "";
        public string Base64Content { get; set; } = "";

        public string FileUrl { get; set; } = "";
        
        public int Size { get; set; }

        [ForeignKey("OutlookEmailEntity")]
        public int OutlookEmailEntityId { get; set; }
        public virtual OutlookEmailEntity OutlookEmailEntity { get; set; } = null!;
    }
}