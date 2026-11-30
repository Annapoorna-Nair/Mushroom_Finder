using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Mushroom_Finder.Models;

public sealed class ForumComment
{
    [Key]
    public int ForumCommentId { get; set; }

    [Required]
    public int ForumPostId { get; set; }

    public ForumPost ForumPost { get; set; } = null!;

    [Required]
    public string AuthorId { get; set; } = string.Empty;

    public IdentityUser Author { get; set; } = null!;

    [Required]
    [StringLength(1000)]
    public string Body { get; set; } = string.Empty;

    public DateTimeOffset CreatedUtc { get; set; } = DateTimeOffset.UtcNow;
}
