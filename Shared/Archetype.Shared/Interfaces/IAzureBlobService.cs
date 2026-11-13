namespace Archetype.Shared.Interfaces;

public interface IAzureBlobService
{
    Task<AzureBlobUploadResult> UploadAsync(AzureBlobUploadCommand command);
    Task<AzureBlobDeleteResult> DeleteAsync(AzureBlobDeleteCommand deleteRequest);
}