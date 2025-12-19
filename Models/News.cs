namespace NewsPortal.Models
{
    public class News
    {
        public int NewsId { get; set; }
        public string Title { get; set; }
        public string Slug { get; set; }
        public string Summary { get; set; }
        public string Content { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; }

        public int CountryId { get; set; }
        public Country Country { get; set; }

        public string AuthorId { get; set; }
        public ApplicationUser Author { get; set; }

        public string CoverImageUrl { get; set; }
        public bool IsPublished { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? PublishedAt { get; set; }
    }
}
