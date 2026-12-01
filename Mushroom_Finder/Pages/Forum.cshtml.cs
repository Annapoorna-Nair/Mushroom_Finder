using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Mushroom_Finder.Data;
using Mushroom_Finder.Models;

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

    public int? OpenPostId { get; private set; }

    public int? EditingCommentId { get; private set; }

    public int? ValidationPostId { get; private set; }

    public int? ValidationCommentId { get; private set; }

    public string? ValidationMessage { get; private set; }

    public string PendingCommentBody { get; private set; } = string.Empty;

    public string PendingEditCommentBody { get; private set; } = string.Empty;

    [TempData]
    public string? StatusMessage { get; set; }

    public async Task OnGetAsync(int? openPostId = null, int? editCommentId = null)
    {
        OpenPostId = openPostId;
        EditingCommentId = editCommentId;

        await LoadPostsAsync(GetCurrentUserId());

        if (EditingCommentId.HasValue)
        {
            var editableComment = Posts
                .SelectMany(post => post.Comments)
                .FirstOrDefault(comment => comment.ForumCommentId == EditingCommentId.Value && comment.IsOwnedByCurrentUser);

            if (editableComment is null)
            {
                EditingCommentId = null;
            }
            else
            {
                PendingEditCommentBody = editableComment.Body;
                OpenPostId ??= editableComment.ForumPostId;
            }
        }
    }

    public async Task<IActionResult> OnPostAddCommentAsync(int forumPostId, string? commentBody)
    {
        var currentUserId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(currentUserId))
        {
            return Challenge();
        }

        OpenPostId = forumPostId;
        PendingCommentBody = commentBody ?? string.Empty;

        if (!await _dbContext.ForumPosts.AsNoTracking().AnyAsync(post => post.ForumPostId == forumPostId))
        {
            return NotFound();
        }

        var normalizedBody = (commentBody ?? string.Empty).Trim();
        if (normalizedBody.Length == 0)
        {
            ValidationPostId = forumPostId;
            ValidationMessage = "Please enter a comment.";
            await LoadPostsAsync(currentUserId);
            return Page();
        }

        if (normalizedBody.Length > 1000)
        {
            ValidationPostId = forumPostId;
            ValidationMessage = "Comments cannot exceed 1,000 characters.";
            await LoadPostsAsync(currentUserId);
            return Page();
        }

        var comment = new ForumComment
        {
            ForumPostId = forumPostId,
            AuthorId = currentUserId,
            Body = normalizedBody,
            CreatedUtc = DateTimeOffset.UtcNow
        };

        _dbContext.ForumComments.Add(comment);
        await _dbContext.SaveChangesAsync();

        StatusMessage = "Your comment has been posted.";
        return RedirectToPage("/Forum", new { openPostId = forumPostId });
    }

    public async Task<IActionResult> OnPostSaveCommentAsync(int forumPostId, int commentId, string? commentBody)
    {
        var currentUserId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(currentUserId))
        {
            return Challenge();
        }

        OpenPostId = forumPostId;
        EditingCommentId = commentId;
        PendingEditCommentBody = commentBody ?? string.Empty;

        var comment = await _dbContext.ForumComments
            .FirstOrDefaultAsync(c => c.ForumCommentId == commentId && c.ForumPostId == forumPostId && c.AuthorId == currentUserId);

        if (comment is null)
        {
            return NotFound();
        }

        var normalizedBody = (commentBody ?? string.Empty).Trim();
        if (normalizedBody.Length == 0)
        {
            ValidationPostId = forumPostId;
            ValidationCommentId = commentId;
            ValidationMessage = "Please enter a comment.";
            await LoadPostsAsync(currentUserId);
            return Page();
        }

        if (normalizedBody.Length > 1000)
        {
            ValidationPostId = forumPostId;
            ValidationCommentId = commentId;
            ValidationMessage = "Comments cannot exceed 1,000 characters.";
            await LoadPostsAsync(currentUserId);
            return Page();
        }

        comment.Body = normalizedBody;
        await _dbContext.SaveChangesAsync();

        StatusMessage = "Your comment has been updated.";
        return RedirectToPage("/Forum", new { openPostId = forumPostId });
    }

    public async Task<IActionResult> OnPostDeleteCommentAsync(int forumPostId, int commentId)
    {
        var currentUserId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(currentUserId))
        {
            return Challenge();
        }

        var comment = await _dbContext.ForumComments
            .FirstOrDefaultAsync(c => c.ForumCommentId == commentId && c.ForumPostId == forumPostId && c.AuthorId == currentUserId);

        if (comment is null)
        {
            return NotFound();
        }

        _dbContext.ForumComments.Remove(comment);
        await _dbContext.SaveChangesAsync();

        StatusMessage = "Your comment has been deleted.";
        return RedirectToPage("/Forum", new { openPostId = forumPostId });
    }

    private async Task LoadPostsAsync(string? currentUserId)
    {
        var posts = await _dbContext.ForumPosts
            .AsNoTracking()
            .Include(post => post.Author)
            .Include(post => post.Comments)
                .ThenInclude(comment => comment.Author)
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
                !string.IsNullOrWhiteSpace(currentUserId) && post.AuthorId == currentUserId,
                post.Comments
                    .OrderBy(comment => comment.CreatedUtc)
                    .Select(comment => new ForumCommentViewModel(
                        comment.ForumCommentId,
                        post.ForumPostId,
                        SanitizePublicUserName(comment.Author?.UserName),
                        comment.CreatedUtc,
                        comment.Body,
                        !string.IsNullOrWhiteSpace(currentUserId) && comment.AuthorId == currentUserId))
                    .ToList()))
            .ToList();
    }

    private string? GetCurrentUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier);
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
        bool IsOwnedByCurrentUser,
        IReadOnlyList<ForumCommentViewModel> Comments)
    {
        public int CommentCount => Comments.Count;

        public string DisplayDate => CreatedUtc.ToLocalTime().ToString("MMM d, yyyy h:mm tt");
    }

    public sealed record ForumCommentViewModel(
        int ForumCommentId,
        int ForumPostId,
        string AuthorDisplayName,
        DateTimeOffset CreatedUtc,
        string Body,
        bool IsOwnedByCurrentUser)
    {
        public string DisplayDate => CreatedUtc.ToLocalTime().ToString("MMM d, yyyy h:mm tt");
    }
}
