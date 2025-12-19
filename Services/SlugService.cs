namespace NewsPortal.Services
{
    public class SlugService
    {
        public string GenerateSlug(string text)
        {
            return text
                .ToLower()
                .Replace(" ", "-")
                .Replace(".", "")
                .Replace(",", "");
        }
    }
}
