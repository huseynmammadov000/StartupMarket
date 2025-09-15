namespace StartupMarketApp.Models.Requests.File;

public class UploadFilesRequest
{
	public List<IFormFile> Files { get; set; } = [];
	public List<string> PrevFiles { get; set; } = [];
}
