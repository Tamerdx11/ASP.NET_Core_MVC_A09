using Microsoft.AspNetCore.Http;

namespace Business_Logic_Layer.Services;

public interface IDocumentService
{
    Task<string?> UploadAsync(IFormFile file, string folderName);

    bool Delete(string fileName, string folderName);
}
