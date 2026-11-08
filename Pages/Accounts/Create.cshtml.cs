using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using wt_lab5_5razor_vinnik.Data;
using wt_lab5_5razor_vinnik.Models;

namespace wt_lab5_5razor_vinnik.Pages.Accounts;

public class CreateModel : PageModel
{
    [BindProperty]
    public Account Account { get; set; } = new();

    public void OnGet() { }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        Account.Id = AccountStore.Accounts.Any()
            ? AccountStore.Accounts.Max(a => a.Id) + 1
            : 1;

        AccountStore.Accounts.Add(Account);

        return RedirectToPage("./Index");
    }
}