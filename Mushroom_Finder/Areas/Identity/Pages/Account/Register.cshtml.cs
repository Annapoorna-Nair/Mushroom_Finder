using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;

namespace Mushroom_Finder.Areas.Identity.Pages.Account;

[AllowAnonymous]
public class RegisterModel : PageModel
{
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly IUserStore<IdentityUser> _userStore;
    private readonly ILogger<RegisterModel> _logger;
    private readonly IdentityOptions _identityOptions;

    public RegisterModel(
        UserManager<IdentityUser> userManager,
        IUserStore<IdentityUser> userStore,
        SignInManager<IdentityUser> signInManager,
        ILogger<RegisterModel> logger,
        IOptions<IdentityOptions> identityOptions)
    {
        _userManager = userManager;
        _userStore = userStore;
        _signInManager = signInManager;
        _logger = logger;
        _identityOptions = identityOptions.Value;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string? ReturnUrl { get; set; }

    public IReadOnlyList<string> PasswordRequirements { get; private set; } = [];

    public class InputModel
    {
        [Required]
        [Display(Name = "Community username")]
        [StringLength(256, MinimumLength = 3)]
        public string CommunityUserName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [Display(Name = "Email address")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public void OnGet(string? returnUrl = null)
    {
        ReturnUrl = returnUrl;
        PasswordRequirements = BuildPasswordRequirements();
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        returnUrl ??= Url.Content("~/");
        ReturnUrl = returnUrl;
        PasswordRequirements = BuildPasswordRequirements();

        if (!ModelState.IsValid)
        {
            return Page();
        }

        if (await _userManager.FindByNameAsync(Input.CommunityUserName) is not null)
        {
            ModelState.AddModelError("Input.CommunityUserName", "That community username is already taken.");
        }

        if (await _userManager.FindByEmailAsync(Input.Email) is not null)
        {
            ModelState.AddModelError("Input.Email", "That email address is already in use.");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var user = CreateUser();

        await _userStore.SetUserNameAsync(user, Input.CommunityUserName, CancellationToken.None);
        await GetEmailStore().SetEmailAsync(user, Input.Email, CancellationToken.None);
        var result = await _userManager.CreateAsync(user, Input.Password);

        if (result.Succeeded)
        {
            _logger.LogInformation("User created a new account with password.");

            if (_userManager.Options.SignIn.RequireConfirmedAccount)
            {
                TempData["StatusMessage"] = "Registration succeeded. Account confirmation is required by current server settings.";
                return RedirectToPage("./Login", new { returnUrl });
            }

            await _signInManager.SignInAsync(user, isPersistent: false);
            return LocalRedirect(returnUrl);
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }

        return Page();
    }

    private IdentityUser CreateUser()
    {
        try
        {
            return Activator.CreateInstance<IdentityUser>();
        }
        catch
        {
            throw new InvalidOperationException($"Can't create an instance of '{nameof(IdentityUser)}'. " +
                $"Ensure that '{nameof(IdentityUser)}' is not an abstract class and has a parameterless constructor.");
        }
    }

    private IUserEmailStore<IdentityUser> GetEmailStore()
    {
        if (!_userManager.SupportsUserEmail)
        {
            throw new NotSupportedException("The default UI requires a user store with email support.");
        }

        return (IUserEmailStore<IdentityUser>)_userStore;
    }

    private IReadOnlyList<string> BuildPasswordRequirements()
    {
        var requirements = new List<string>
        {
            $"At least {_identityOptions.Password.RequiredLength} characters"
        };

        if (_identityOptions.Password.RequireDigit)
        {
            requirements.Add("At least one number");
        }

        if (_identityOptions.Password.RequireLowercase)
        {
            requirements.Add("At least one lowercase letter");
        }

        if (_identityOptions.Password.RequireUppercase)
        {
            requirements.Add("At least one uppercase letter");
        }

        if (_identityOptions.Password.RequireNonAlphanumeric)
        {
            requirements.Add("At least one symbol");
        }

        if (_identityOptions.Password.RequiredUniqueChars > 1)
        {
            requirements.Add($"At least {_identityOptions.Password.RequiredUniqueChars} unique characters");
        }

        return requirements;
    }
}
