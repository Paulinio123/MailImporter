using GIP.Core.DataModels.Entities;
using Microsoft.EntityFrameworkCore;

namespace GIP.Core.DataAccess
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions options) :
            base(options)
        {
        }

        public DbSet<Task> Tasks { get; set; }

        public DbSet<TaskTrail> TaskTrails { get; set; }

        public DbSet<ProcessConfiguration> ProcessConfigurations { get; set; }

        public DbSet<Log> Logs { get; set; }

        public DbSet<User> Users { get; set; }

        // ============================================
        // NEW DbSets (Add these - from DataContext)
        // ============================================
        public DbSet<OutlookEmailEntity> OutlookEmails { get; set; }
        public DbSet<OutlookAttachmentEntity> OutlookAttachments { get; set; }
        public DbSet<Users> ScansysUsers { get; set; } // ⚠️ Renamed to avoid conflict with User
        public DbSet<EmailEntity> Emails { get; set; }
        public DbSet<AttachmentEntity> Attachments { get; set; }
        public DbSet<MailBox> MailBoxes { get; set; }
        public DbSet<InvoiceEntity> Invoices { get; set; }
        public DbSet<ImapEmailEntity> ImapEmails { get; set; }
        public DbSet<ImapAttachmentEntity> ImapAttachments { get; set; }
        public DbSet<OrganizationalSettings> OrganizationalSettings { get; set; }
        public DbSet<Organization> Organizations { get; set; }
        public DbSet<OrganizationInvitation> OrganizationInvitations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ============================================
            // NEW Configurations (from DataContext)
            // ============================================

            // ✅ GmailMessageId should be unique per email
            modelBuilder.Entity<EmailEntity>()
                .HasIndex(e => e.GmailMessageId)
                .IsUnique();

            // ✅ EmailEntity -> AttachmentEntity relationship (Cascade delete)
            modelBuilder.Entity<EmailEntity>()
                .HasMany(e => e.Attachments)
                .WithOne(a => a.Email)
                .HasForeignKey(a => a.EmailId)
                .OnDelete(DeleteBehavior.Cascade);

            // ✅ OutlookEmailEntity -> OutlookAttachmentEntity relationship (Cascade delete)
            modelBuilder.Entity<OutlookEmailEntity>()
                .HasMany(e => e.OutlookAttachments)
                .WithOne(a => a.OutlookEmailEntity)
                .HasForeignKey(a => a.OutlookEmailEntityId)
                .OnDelete(DeleteBehavior.Cascade);

            // ✅ InvoiceEntity relationships
            // Note: EmailId can reference either EmailEntity (Gmail) or OutlookEmailEntity (Outlook) depending on EmailType
            // We cannot use a foreign key constraint since it references different tables based on EmailType
            // EmailId is stored as an integer but without FK constraint - relationship handled in code based on EmailType
            
            // Ignore the Email navigation property to prevent EF Core from creating a foreign key
            modelBuilder.Entity<InvoiceEntity>()
                .Ignore(i => i.Email);

            // ✅ AttachmentId can reference AttachmentEntity (Gmail), OutlookAttachmentEntity (Outlook), or ImapAttachmentEntity (IMAP)
            // We cannot use a foreign key constraint since it references different tables based on EmailType
            // AttachmentId is stored as an integer but without FK constraint - relationship handled in code based on EmailType
            // The Attachment navigation property is also ignored (handled in code)

            // ✅ ImapEmailEntity -> ImapAttachmentEntity (Cascade delete)
            modelBuilder.Entity<ImapEmailEntity>()
                .HasMany(e => e.ImapAttachments)
                .WithOne(a => a.ImapEmailEntity)
                .HasForeignKey(a => a.ImapEmailEntityId)
                .OnDelete(DeleteBehavior.Cascade);

            // ✅ Idempotency: one MessageId per folder type (Invoices/Orders/OrderConfirmations)
            modelBuilder.Entity<ImapEmailEntity>()
                .HasIndex(e => new { e.MessageId, e.FolderType })
                .IsUnique();

            modelBuilder.Entity<OrganizationalSettings>()
                .HasIndex(o => new { o.OrganizationId, o.Name });

            modelBuilder.Entity<OrganizationalSettings>()
                .HasIndex(o => new { o.OrganizationId, o.IsPrimary })
                .HasFilter("[IsPrimary] = 1 AND [DeletedAt] IS NULL")
                .IsUnique();

            modelBuilder.Entity<OrganizationalSettings>()
                .HasOne<Organization>()
                .WithMany()
                .HasForeignKey(o => o.OrganizationId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Users>()
                .HasIndex(u => u.OrganizationId);

            modelBuilder.Entity<Users>()
                .HasIndex(u => u.ActiveAdministrationId);

            modelBuilder.Entity<MailBox>()
                .HasIndex(m => new { m.UserId, m.AdministrationId, m.Type, m.Status });

            modelBuilder.Entity<Users>()
                .Property(u => u.OrganizationRole)
                .HasMaxLength(30)
                .HasDefaultValue("Administrator");

            // Sentinel 0 is not a defined UserRole value; use DB default (Administrator) only when unset.
            modelBuilder.Entity<Users>()
                .Property(u => u.Role)
                .HasConversion<string>()
                .HasMaxLength(30)
                .HasDefaultValue(UserRole.Administrator)
                .HasSentinel((UserRole)0);

            modelBuilder.Entity<OrganizationInvitation>()
                .HasIndex(i => i.InvitationToken)
                .IsUnique();

            modelBuilder.Entity<OrganizationInvitation>()
                .HasIndex(i => new { i.OrganizationId, i.AdministrationId, i.Status, i.CreatedAt });
        }
    }
}
