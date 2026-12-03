using Chincisan_Laura_Lab2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Chincisan_Laura_Lab2.Pages.BookPages;

public class EditModel : BookCategoriesPageModel
{
    private readonly Chincisan_Laura_Lab2Context _context;

    public EditModel(Chincisan_Laura_Lab2Context context)
    {
        _context = context;
    }

    [BindProperty]
    public Book Book { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        //luam cartea cu editura, autorul si categoriile
        var book = await _context.Book
            .Include(b => b.Publisher)
            .Include(b => b.Authors)
            .Include(b => b.BookCategories).ThenInclude(b => b.Category)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.ID == id);

        if (book is null)
        {
            return NotFound();
        }

        Book = book;

        //pregatim checkbox-urile cu categorii
        PopulateAssignedCategoryData(_context, Book);

        LoadDropdowns();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id, string[] selectedCategories)
    {
        if (id is null)
        {
            return NotFound();
        }

        var bookToUpdate = await _context.Book
            .Include(i => i.Publisher)
            .Include(i => i.Authors)
            .Include(i => i.BookCategories)
                .ThenInclude(i => i.Category)
            .FirstOrDefaultAsync(s => s.ID == id);

        if (bookToUpdate is null)
        {
            return NotFound();
        }

        //modificam si autorul cartii (sarcina de la lab 2)
        if (await TryUpdateModelAsync<Book>(
            bookToUpdate,
            "Book",
            i => i.Title, i => i.AuthorsID,
            i => i.Price, i => i.PublishingDate, i => i.PublisherID))
        {
            UpdateBookCategories(_context, selectedCategories, bookToUpdate);
            await _context.SaveChangesAsync();
            return RedirectToPage("./Index");
        }

        //daca avem erori pastram bifele de la categorii
        UpdateBookCategories(_context, selectedCategories, bookToUpdate);
        PopulateAssignedCategoryData(_context, bookToUpdate);
        Book = bookToUpdate;
        LoadDropdowns();
        return Page();
    }

    private void LoadDropdowns()
    {
        // incarcam editurile
        ViewData["PublisherID"] = new SelectList(
            _context.Set<Publisher>(),
            "ID",
            "PublisherName",
            Book.PublisherID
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
            "FullName",
            Book.AuthorsID
        );
    }
}
