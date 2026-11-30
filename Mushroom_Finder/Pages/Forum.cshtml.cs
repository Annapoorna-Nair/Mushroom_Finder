using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Mushroom_Finder.Data;

namespace Mushroom_Finder.Pages;

public class ForumModel : PageModel
{
    public const string AllPostsCategory = "All posts";
    public const string MyPostsCategory = "My posts";
    public const string IdRequestCategory = "ID Request";
    public const string JustSharingCategory = "Just Sharing";

    private readonly ApplicationDbContext _dbContext;

    public ForumModel(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public IReadOnlyList<ForumPostViewModel> Posts { get; private set; } = [];

    public bool IsAuthenticated => User.Identity?.IsAuthenticated == true;

    [TempData]
    public string? StatusMessage { get; set; }

    public async Task OnGetAsync()
    {
        var currentUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        var posts = await _dbContext.ForumPosts
            .AsNoTracking()
            .Include(post => post.Author)
            .OrderByDescending(post => post.CreatedUtc)
            .ToListAsync();

        Posts = posts
            .Select(post => new ForumPostViewModel(
                post.ForumPostId,
                post.Category,
                post.Title,
                SanitizePublicUserName(post.Author?.UserName),
                post.CreatedUtc,
                post.Body,
                post.ShowSafetyDisclaimer,
                !string.IsNullOrWhiteSpace(currentUserId) && post.AuthorId == currentUserId))
            .ToList();
    }

    private static string SanitizePublicUserName(string? userName)
    {
        if (string.IsNullOrWhiteSpace(userName) || userName.Contains('@'))
        {
            return "Account";
        }

        return userName;
    }

    public static string GetCategoryDisplayLabel(string category)
    {
        return category switch
        {
            IdRequestCategory => "Help Me Identify",
            JustSharingCategory => "Share a Discovery",
            AllPostsCategory => "All Posts",
            MyPostsCategory => "My Posts",
            _ => category
        };
    }

    public sealed record ForumPostViewModel(
        int ForumPostId,
        string Category,
        string Title,
        string AuthorDisplayName,
        DateTimeOffset CreatedUtc,
        string Body,
        bool ShowSafetyDisclaimer,
        bool IsOwnedByCurrentUser)
    {
        public string DisplayDate => CreatedUtc.ToLocalTime().ToString("MMM d, yyyy h:mm tt");
    }
}
