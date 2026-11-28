using Microsoft.AspNetCore.Http;

namespace Domain.ServicesInerface
{
    public interface IFileStorage
    {
        Task<string> SaveFileAsync(IFormFile file, string folderName, CancellationToken ct = default);
        Task DeleteFileAsync(string fileUrl, CancellationToken ct = default);
    }
}
