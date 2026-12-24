using BlogManagementApp.Models;

namespace BlogManagementApp.ViewModels
{
    /* The BlogPostsIndexViewModel aggregates data needed to display a list of blog posts with pagination and search filter capabilities. 
     * This model facilitates the display of multiple blog posts while allowing users to navigate through pages and filter results based on title or category. 
     * Enhances user experience by providing structured data for listing and searching blog posts.
     */
    public class BlogPostsIndexViewModel
    {
        public List<BlogPost>? Posts { get; set; }
        // Pagination Properties
        public int? CurrentPage { get; set; }
        public int? TotalPages { get; set; }
        // Search Filter Properties
        public string? SearchTitle { get; set; }
        public int? SearchCategoryId { get; set; }
    }
}
