namespace CMSTrain.Application.DTOs.Resource;

public class ResourceDownloadQrCodeDto
{
    public Guid ModuleId { get; set; }
    
    public bool IsMaterialForTraining { get; set; }
}