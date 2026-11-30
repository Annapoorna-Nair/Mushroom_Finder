using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Mushroom_Finder.Areas.Identity.Pages.Account.Manage;

[Authorize]
public class DownloadPersonalDataModel : PageModel
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly ILogger<DownloadPersonalDataModel> _logger;

    public DownloadPersonalDataModel(
        UserManager<IdentityUser> userManager,
        ILogger<DownloadPersonalDataModel> logger)
    {
        _userManager = userManager;
        _logger = logger;
    }

    public IActionResult OnGet()
    {
        return RedirectToPage("./PersonalData");
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return NotFound($"Unable to load user with ID '{_userManager.GetUserId(User)}'.");
        }

        _logger.LogInformation("User with ID '{UserId}' asked for their personal data.", _userManager.GetUserId(User));

        var personalData = new Dictionary<string, string?>
        {
            [nameof(IdentityUser.Id)] = user.Id,
            [nameof(IdentityUser.UserName)] = user.UserName,
            [nameof(IdentityUser.Email)] = user.Email,
            [nameof(IdentityUser.PhoneNumber)] = user.PhoneNumber
        };

        var bytes = Encoding.UTF8.GetBytes(System.Text.Json.JsonSerializer.Serialize(personalData, new System.Text.Json.JsonSerializerOptions { WriteIndented = true }));
        HttpContext.Response.Headers.TryAdd("Content-Disposition", "attachment; filename=PersonalData.json");
        return File(bytes, "application/json");
    }
}
