using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace GIP.Core.Services
{
    public class AttachmentHelper
    {
        private readonly IConfiguration _config;
        private readonly ILogger<AttachmentHelper> _logger;

        public AttachmentHelper(IConfiguration config, ILogger<AttachmentHelper> logger)
        {
            _config = config;
            _logger = logger;
        }
        public async Task<string> SaveAttachmentToFileAsync(string userEmail, string fileName, string base64Content)
        {
            try
            {
                var bytes = Convert.FromBase64String(base64Content);
                var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "Attachments", userEmail);

                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                // 👇 Generate full file path (without random GUID first)
                var fullPath = Path.Combine(folderPath, fileName);

                // 🧠 Check if file already exists — skip rewriting
                if (File.Exists(fullPath))
                {
                    _logger.LogInformation("🛑 File already exists: {Path}", fullPath);

                    // Return relative path with leading slash for frontend compatibility (e.g., "/attachments/user@email.com/filename.pdf")
                    var existingRelativePath = $"/attachments/{userEmail}/{fileName}".Replace("\\", "/");
                    return existingRelativePath;
                }

                // ✅ If not exists, create unique name and save
                var uniqueName = $"{Guid.NewGuid()}_{fileName}";
                fullPath = Path.Combine(folderPath, uniqueName);

                await File.WriteAllBytesAsync(fullPath, bytes);

                // Return relative path with leading slash for frontend compatibility (e.g., "/attachments/user@email.com/guid_filename.pdf")
                var relativePath = $"/attachments/{userEmail}/{uniqueName}".Replace("\\", "/");
                return relativePath;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Failed to save attachment for {Email}", userEmail);
                return string.Empty;
            }
        }
    }
}
