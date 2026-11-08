using Microsoft.AspNetCore.Mvc.RazorPages;
using wt_lab5_5razor_vinnik.Data;
using wt_lab5_5razor_vinnik.Models;

namespace wt_lab5_5razor_vinnik.Pages.Accounts;

public class IndexModel : PageModel
{
    public List<Account> Accounts { get; set; } = new();

    public void OnGet()
    {
        Accounts = AccountStore.Accounts;
    }
}