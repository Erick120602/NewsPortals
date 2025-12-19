public class FileStorageService
{
    private readonly IWebHostEnvironment env;
    public FileStorageService(IWebHostEnvironment env) => this.env = env;

    public async Task<string> SaveFile(IFormFile file)
    {
        var dir = Path.Combine(env.WebRootPath, "uploads");
        if (!Directory.Exists(dir))
            Directory.CreateDirectory(dir);

        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
        var filePath = Path.Combine(dir, fileName);

        using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);

        return $"/uploads/{fileName}";
    }
}
