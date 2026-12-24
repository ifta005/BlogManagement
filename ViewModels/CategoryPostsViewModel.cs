using BlogManagementApp.Models;

namespace BlogManagementApp.ViewModels
{
    /* The CategoryPostsViewModel aggregates data needed to display a list of blog posts filtered by category with pagination capabilities. 
     * This model facilitates the display of blog posts belonging to a specific category while allowing users to navigate through pages. 
     * Enhances user experience by providing structured data for category-specific listings.
     */
    public class CategoryPostsViewModel
    {
        public List<BlogPost>? Posts { get; set; }
        public int? CurrentPage { get; set; }
        public int? TotalPages { get; set; }
        public string? CategoryName { get; set; }
        public int? CategoryId { get; set; }
    }
}
