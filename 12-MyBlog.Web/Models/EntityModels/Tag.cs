namespace _12_MyBlog.Web.Models.EntityModels
{
    public class Tag
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        //Relationship with BlogPost many-to-many
        public ICollection<BlogPost> BlogPosts { get; set; } = new HashSet<BlogPost>(); //Collection navigation property
    }
}
