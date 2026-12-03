using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Chincisan_Laura_Lab2.Models;
using Chincisan_Laura_Lab2.ViewModels;

namespace Chincisan_Laura_Lab2.Pages.CategoryPages;

public class IndexModel : PageModel
{
    private readonly Chincisan_Laura_Lab2Context _context;

    public IndexModel(Chincisan_Laura_Lab2Context context)
    {
        _context = context;
    }

    public IList<Category> Category { get; set; } = default!;

    public CategoryIndexData CategoryData { get; set; }
    public int CategoryID { get; set; }

    public async Task OnGetAsync(int? id)
    {
        CategoryData = new CategoryIndexData();
        //luam categoriile cu cartile si autorii lor
        CategoryData.Categories = await _context.Category
            .Include(i => i.BookCategories)
                .ThenInclude(bc => bc.Book)
                    .ThenInclude(b => b.Authors)
            .OrderBy(i => i.CategoryName)
            .ToListAsync();

        //daca e selectata o categorie luam cartile din ea
        if (id != null)
        {
            CategoryID = id.Value;
            Category category = CategoryData.Categories
                .Where(i => i.ID == id.Value).Single();
            CategoryData.Books = category.BookCategories.Select(bc => bc.Book);
        }
    }
}
