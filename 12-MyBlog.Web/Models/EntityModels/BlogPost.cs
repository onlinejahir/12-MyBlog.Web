namespace _12_MyBlog.Web.Models.EntityModels
{
    public class BlogPost
    {
        public Guid Id { get; set; }
        public string Heading { get; set; } = string.Empty;
        public string PageTitle { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string ShortDescription { get; set; } = string.Empty;
        public string FeaturedImageUrl { get; set; } = string.Empty;
        public string UrlHandle { get; set; } = string.Empty;
        public DateTime PublishedDate { get; set; }
        public string Author { get; set; } = string.Empty;
        public bool Visible { get; set; }
        //Relationship with Tag many-to-many
        public ICollection<Tag> Tags { get; set; } = new HashSet<Tag>(); //Collection navigation property
    }
}
