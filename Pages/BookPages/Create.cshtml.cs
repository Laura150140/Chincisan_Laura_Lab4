using Chincisan_Laura_Lab2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Chincisan_Laura_Lab2.Pages.BookPages;

public class CreateModel : BookCategoriesPageModel
{
    private readonly Chincisan_Laura_Lab2Context _context;

    public CreateModel(Chincisan_Laura_Lab2Context context)
    {
        _context = context;
    }

    public IActionResult OnGet()
    {
        LoadDropdowns();

        //cartea noua nu are inca nicio categorie
        var book = new Book();
        book.BookCategories = new List<BookCategory>();

        PopulateAssignedCategoryData(_context, book);

        return Page();
    }

    [BindProperty]
    public Book Book { get; set; } = default!;

    public async Task<IActionResult> OnPostAsync(string[] selectedCategories)
    {
        //facem lista de categorii din checkbox-urile bifate
        var newBook = new Book();
        newBook.BookCategories = new List<BookCategory>();
        if (selectedCategories != null)
        {
            foreach (var cat in selectedCategories)
            {
                var catToAdd = new BookCategory
                {
                    CategoryID = int.Parse(cat)
                };
                newBook.BookCategories.Add(catToAdd);
            }
        }

        if (!ModelState.IsValid)
        {
            LoadDropdowns();
            PopulateAssignedCategoryData(_context, newBook);
            return Page();
        }

        Book.BookCategories = newBook.BookCategories;
        _context.Book.Add(Book);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }

    private void LoadDropdowns()
    {
        // incarcam editurile
        ViewData["PublisherID"] = new SelectList(
            _context.Set<Publisher>(),
            "ID",
            "PublisherName"
        );

        // incarcam autorii cu numele complet
        var authors = _context.Authors
            .OrderBy(a => a.LastName)
            .ToList()
            .Select(a => new
            {
                a.ID,
                FullName = a.FirstName + " " + a.LastName
            });

        ViewData["AuthorsID"] = new SelectList(
            authors,
            "ID",
            "FullName"
        );
    }
}
