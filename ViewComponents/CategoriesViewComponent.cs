using BlogManagementApp.Data;
using BlogManagementApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlogManagementApp.ViewComponents
{
    /* The CategoriesViewComponent is responsible for retrieving and displaying a list of blog categories. 
     * It interacts with the BlogManagementDBContext to fetch categories from the database, ordered by name. 
     * This component enhances modularity by encapsulating category-related logic and presentation, allowing it to be reused across different views.
     */
    public class CategoriesViewComponent : ViewComponent
    {
        private readonly BlogManagementDBContext _context;

        //Constructor: Injects the BlogManagementDBContext to access category data from the database.
        public CategoriesViewComponent(BlogManagementDBContext context)
        {
            _context = context;
        }

        //InvokeAsync Method: Asynchronously fetches all categories ordered by name and passes them to the corresponding view.
        public async Task<IViewComponentResult> InvokeAsync()
        {
            List<Category> categories = await _context.Categories.OrderBy(c => c.Name).ToListAsync();
            //View Location shuld be : Views/Shared/Components/Categories/Default.cshtml
            return View(categories);
        }
    }
}
