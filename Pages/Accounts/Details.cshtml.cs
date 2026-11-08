using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using wt_lab5_5razor_vinnik.Data;
using wt_lab5_5razor_vinnik.Models;

namespace wt_lab5_5razor_vinnik.Pages.Accounts;

public class DetailsModel : PageModel
{
    public Account? Account { get; set; }

    public IActionResult OnGet(int id)
    {
        Account = AccountStore.Accounts.FirstOrDefault(a => a.Id == id);
        if (Account == null)
        {
            return NotFound();
        }
        return Page();
    }
}   