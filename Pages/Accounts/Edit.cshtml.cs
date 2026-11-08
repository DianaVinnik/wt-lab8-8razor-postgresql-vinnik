using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using wt_lab5_5razor_vinnik.Data;
using wt_lab5_5razor_vinnik.Models;

namespace wt_lab5_5razor_vinnik.Pages.Accounts;

public class EditModel : PageModel
{
    [BindProperty]
    public Account Account { get; set; } = new();

    public IActionResult OnGet(int id)
    {
        var acc = AccountStore.Accounts.FirstOrDefault(a => a.Id == id);
        if (acc == null)
        {
            return NotFound();
        }
        Account = acc;
        return Page();
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var acc = AccountStore.Accounts.FirstOrDefault(a => a.Id == Account.Id);
        if (acc == null)
        {
            return NotFound();
        }

        acc.Owner = Account.Owner;
        acc.AccountNumber = Account.AccountNumber;
        acc.Balance = Account.Balance;
        acc.AccountType = Account.AccountType;
        acc.IsActive = Account.IsActive;

        return RedirectToPage("./Index");
    }
}