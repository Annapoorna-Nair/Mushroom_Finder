using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Mushroom_Finder.Data;

namespace Mushroom_Finder.Pages.ForumPosts;

[Authorize]
public class EditModel : PageModel
{
    public const string IdRequestCategory = "ID Request";
    public const string JustSharingCategory = "Just Sharing";

    private static readonly HashSet<string> AllowedCategories =
    [
        IdRequestCategory,
        JustSharingCategory
    ];

    private readonly ApplicationDbContext _dbContext;

    public EditModel(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public int ForumPostId { get; private set; }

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

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(currentUserId))
        {
            return Challenge();
        }

        var post = await _dbContext.ForumPosts
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.ForumPostId == id && p.AuthorId == currentUserId);

        if (post is null)
        {
            return NotFound();
        }

        ForumPostId = post.ForumPostId;
        Input = new InputModel
        {
            Category = post.Category,
            Title = post.Title,
            Body = post.Body
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(currentUserId))
        {
            return Challenge();
        }

        ForumPostId = id;

        if (!AllowedCategories.Contains(Input.Category))
        {
            ModelState.AddModelError(nameof(Input.Category), "Please select a valid category.");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var post = await _dbContext.ForumPosts
            .FirstOrDefaultAsync(p => p.ForumPostId == id && p.AuthorId == currentUserId);

        if (post is null)
        {
            return NotFound();
        }

        post.Category = Input.Category;
        post.Title = Input.Title.Trim();
        post.Body = Input.Body.Trim();
        post.ShowSafetyDisclaimer = Input.Category == IdRequestCategory;

        await _dbContext.SaveChangesAsync();

        StatusMessage = "Your post has been updated.";

        return RedirectToPage("/Forum");
    }
}
