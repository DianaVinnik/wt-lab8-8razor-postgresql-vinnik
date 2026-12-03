using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using wt_lab5_5razor_vinnik.Data;
using wt_lab5_5razor_vinnik.Models;

namespace wt_lab5_5razor_vinnik.Pages.Accounts;

public class CreateModel : PageModel
{
    private readonly AppDbContext _context;

    public CreateModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Account Account { get; set; } = new();

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Accounts.Add(Account);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}