using Microsoft.EntityFrameworkCore;
using Mushroom_Finder.Data;

namespace Mushroom_Finder.Api;

public static class ForumApiEndpoints
{
    private const string SafetyDisclaimerText = "Community suggestions do not confirm mushroom identification or edibility. Never use them to determine whether a mushroom is safe to eat.";

    public static IEndpointRouteBuilder MapForumApiEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/forum");

        group.MapGet("/posts", async (ApplicationDbContext dbContext) =>
        {
            var posts = await dbContext.ForumPosts
                .AsNoTracking()
                .Include(post => post.Author)
                .Include(post => post.Comments)
                .OrderByDescending(post => post.CreatedUtc)
                .Select(post => ToDto(
                    post.ForumPostId,
                    post.Category,
                    post.Title,
                    post.Body,
                    post.Author.UserName,
                    post.CreatedUtc,
                    post.Comments.Count,
                    post.ShowSafetyDisclaimer))
                .ToListAsync();

            return Results.Ok(posts);
        });

        group.MapGet("/posts/{id:int}", async (int id, ApplicationDbContext dbContext) =>
        {
            var post = await dbContext.ForumPosts
                .AsNoTracking()
                .Include(p => p.Author)
                .Include(p => p.Comments)
                .Where(p => p.ForumPostId == id)
                .Select(p => ToDto(
                    p.ForumPostId,
                    p.Category,
                    p.Title,
                    p.Body,
                    p.Author.UserName,
                    p.CreatedUtc,
                    p.Comments.Count,
                    p.ShowSafetyDisclaimer))
                .FirstOrDefaultAsync();

            return post is null ? Results.NotFound() : Results.Ok(post);
        });

        return endpoints;
    }

    private static ForumPostResponseDto ToDto(
        int forumPostId,
        string category,
        string title,
        string body,
        string? userName,
        DateTimeOffset createdUtc,
        int commentCount,
        bool showSafetyDisclaimer)
    {
        return new ForumPostResponseDto(
            forumPostId,
            GetCategoryDisplayLabel(category),
            title,
            body,
            SanitizePublicUserName(userName),
            createdUtc,
            commentCount,
            showSafetyDisclaimer,
            showSafetyDisclaimer ? SafetyDisclaimerText : null);
    }

    private static string SanitizePublicUserName(string? userName)
    {
        if (string.IsNullOrWhiteSpace(userName) || userName.Contains('@'))
        {
            return "Account";
        }

        return userName;
    }

    private static string GetCategoryDisplayLabel(string category)
    {
        return category switch
        {
            "ID Request" => "Help Me Identify",
            "Just Sharing" => "Share a Discovery",
            _ => category
        };
    }
}
