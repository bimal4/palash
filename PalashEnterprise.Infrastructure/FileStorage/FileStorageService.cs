using Microsoft.AspNetCore.Hosting;
using PalashEnterprise.Application.Interfaces.Services.Common;
using System;
using System.IO;
using System.Threading.Tasks;

namespace PalashEnterprise.Infrastructure.FileStorage
{
    
    public class FileStorageService : IFileStorageService
    {
        private readonly IWebHostEnvironment _env;

        public FileStorageService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public async Task<string> SaveAsync(Stream content, string originalFileName, string subFolder)
        {
            var webRoot = _env.WebRootPath;

            if (string.IsNullOrWhiteSpace(webRoot))
                webRoot = Path.Combine(_env.ContentRootPath, "wwwroot");

            var targetFolder = Path.Combine(webRoot, "images", subFolder);
            Directory.CreateDirectory(targetFolder);

            var safeExtension = Path.GetExtension(originalFileName);
            if (string.IsNullOrWhiteSpace(safeExtension))
                safeExtension = ".jpg";

            var storedFileName = $"{Guid.NewGuid():N}{safeExtension}";
           // var fullPath = Path.Combine(targetFolder, storedFileName);

            await using (var fileStream = new FileStream(storedFileName, FileMode.Create))
            {
                await content.CopyToAsync(fileStream);
            }

            //return $"images/{subFolder}/{storedFileName}";
            return storedFileName;
        }
    }
}
