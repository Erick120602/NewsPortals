namespace NewsPortal.Models.DTOs
{
    public class NewsDto
    {
        public int NewsId { get; set; }
        public string Title { get; set; }
        public string Slug { get; set; }
        public string Summary { get; set; }
        public string Content { get; set; }
        public string Category { get; set; }
        public string Country { get; set; }
        public string Author { get; set; }
        public DateTime? PublishedAt { get; set; }
    }
}
