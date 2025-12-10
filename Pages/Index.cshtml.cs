using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Portfolio.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;

        // The list that the View will access
        public List<Project> Projects { get; set; } = new();

        public IndexModel(ILogger<IndexModel> logger)
        {
            _logger = logger;
        }

        public void OnGet()
        {
            // Simulating fetching data from a database
            Projects = new List<Project>
            {
                new Project
                {
                    Id = 1,
                    Title = "MelParts E-Commerce",
                    Description = "A website for motorcycle parts and accessories.",
                    ImageUrl = "https://images.unsplash.com/photo-1558618666-fcd25c85cd64?ixlib=rb-1.2.1&auto=format&fit=crop&w=1350&q=80",
                    ProjectLink = "https://zak-ku.github.io/website/",
                    Tags = new[] { "HTML", "CSS", "JAVASCRIPT" }
                },
                new Project
                {
                    Id = 2,
                    Title = "Tech Support Bot",
                    Description = "A AI chatbot to help solve problem for laptops and PC.",
                    ImageUrl = "https://art.pixilart.com/8b6698a852323f3.gif",
                    ProjectLink = "https://zak-ku.github.io/Chatbot/",
                    Tags = new[] { "HTML", "CSS", "JAVASCRIPT", "AI" }
                },
                new Project
                {
                    Id = 3,
                    Title = "CIRCLE",
                    Description = "A mobile project for calculating the area, diameter, circumference of a circle",
                    ImageUrl = "https://placehold.co/600x400/8e44ad/ffffff?text=Circle",
                    ProjectLink = "https://github.com/zak-ku/Circle",
                    Tags = new[] { ".NET MAUI" }
                }
            };
        }
    }
}
