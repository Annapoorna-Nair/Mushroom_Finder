using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Mushroom_Finder.Data;
using Mushroom_Finder.Models;

namespace Mushroom_Finder.Pages.ForumPosts;

[Authorize]
public class CreateModel : PageModel
{
    public const string IdRequestCategory = "ID Request";
    public const string JustSharingCategory = "Just Sharing";

    private static readonly HashSet<string> AllowedCategories =
    [
        IdRequestCategory,
        JustSharingCategory
    ];

    private readonly ApplicationDbContext _dbContext;
    private readonly UserManager<IdentityUser> _userManager;

    public CreateModel(ApplicationDbContext dbContext, UserManager<IdentityUser> userManager)
    {
        _dbContext = dbContext;
        _userManager = userManager;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    [TempData]
    public string? StatusMessage { get; set; }

    public IReadOnlyList<CategoryOption> Categories { get; } =
    [
        new(IdRequestCategory, "Help Me Identify", "Ask the community about a mushroom you found."),
        new(JustSharingCategory, "Share a Discovery", "Share an interesting mushroom find or experience.")
    ];

    public sealed record CategoryOption(string Value, string Label, string Description);

    public class InputModel
    {
        [Required]
        [Display(Name = "Category")]
        public string Category { get; set; } = string.Empty;

        [Required]
        [StringLength(300, MinimumLength = 5)]
        [Display(Name = "Post title")]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(4000, MinimumLength = 10)]
        [Display(Name = "Tell us about your discovery")]
        public string Body { get; set; } = string.Empty;
    }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!AllowedCategories.Contains(Input.Category))
        {
            ModelState.AddModelError(nameof(Input.Category), "Please select a valid category.");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Challenge();
        }

        var post = new ForumPost
        {
            Category = Input.Category,
            Title = Input.Title.Trim(),
            Body = Input.Body.Trim(),
            AuthorId = userId,
            CreatedUtc = DateTimeOffset.UtcNow,
            ShowSafetyDisclaimer = Input.Category == IdRequestCategory,
            PhotoUrl = null,
            PhotoAltText = null,
            PhotoSourceAndRights = null
        };

        _dbContext.ForumPosts.Add(post);
        await _dbContext.SaveChangesAsync();

        StatusMessage = "Your post has been published.";

        return RedirectToPage("/Forum");
    }
}
