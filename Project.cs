namespace Portfolio
{
    public class Project
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public string ProjectLink { get; set; } = string.Empty; 
        public string[] Tags { get; set; } = Array.Empty<string>();
    }
}
