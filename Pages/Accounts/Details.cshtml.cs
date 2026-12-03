using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using wt_lab5_5razor_vinnik.Data;
using wt_lab5_5razor_vinnik.Models;

namespace wt_lab5_5razor_vinnik.Pages.Accounts;

public class DetailsModel : PageModel
{
    private readonly AppDbContext _context;

    public DetailsModel(AppDbContext context)
    {
        _context = context;
    }

    public Account? Account { get; set; }

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null) return NotFound();

        Account = await _context.Accounts.FirstOrDefaultAsync(m => m.Id == id);
        if (Account == null) return NotFound();

        return Page();
    }
}