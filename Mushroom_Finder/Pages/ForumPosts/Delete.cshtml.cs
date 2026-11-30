using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Mushroom_Finder.Data;

namespace Mushroom_Finder.Pages.ForumPosts;

[Authorize]
public class DeleteModel : PageModel
{
    public const string IdRequestCategory = "ID Request";
    public const string JustSharingCategory = "Just Sharing";

    private readonly ApplicationDbContext _dbContext;

    public DeleteModel(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public PostSummaryViewModel Post { get; private set; } = null!;

    [TempData]
    public string? StatusMessage { get; set; }

    public sealed record PostSummaryViewModel(int ForumPostId, string Category, string Title, string Body, DateTimeOffset CreatedUtc);

    public static string GetCategoryDisplayLabel(string category)
    {
        return category switch
        {
            IdRequestCategory => "Help Me Identify",
            JustSharingCategory => "Share a Discovery",
            _ => category
        };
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

        Post = new PostSummaryViewModel(post.ForumPostId, post.Category, post.Title, post.Body, post.CreatedUtc);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(currentUserId))
        {
            return Challenge();
        }

        var post = await _dbContext.ForumPosts
            .FirstOrDefaultAsync(p => p.ForumPostId == id && p.AuthorId == currentUserId);

        if (post is null)
        {
            return NotFound();
        }

        _dbContext.ForumPosts.Remove(post);
        await _dbContext.SaveChangesAsync();

        StatusMessage = "Your post has been deleted.";

        return RedirectToPage("/Forum");
    }
}
