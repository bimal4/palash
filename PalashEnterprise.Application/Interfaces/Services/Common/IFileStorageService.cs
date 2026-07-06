using System.IO;
using System.Threading.Tasks;

namespace PalashEnterprise.Application.Interfaces.Services.Common
{
    // Deliberately framework-agnostic (Stream in, file name out) so Application
    // never has to reference ASP.NET Core's IFormFile. The real implementation
    // (writing to wwwroot/images/...) lives in PalashEnterprise.Infrastructure.
    public interface IFileStorageService
    {
        /// <summary>
        /// Saves a file stream under the given sub-folder and returns the stored
        /// file name (e.g. "3f1a9c2e_tomato.jpg") to persist in the database.
        /// </summary>
        Task<string> SaveAsync(Stream content, string originalFileName, string subFolder);
    }
}
