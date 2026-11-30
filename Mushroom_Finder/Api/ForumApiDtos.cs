namespace Mushroom_Finder.Api;

public sealed record ForumPostResponseDto(
    int PostId,
    string Category,
    string Title,
    string Description,
    string CommunityUserName,
    DateTimeOffset CreatedUtc,
    int CommentCount,
    bool ShowSafetyDisclaimer,
    string? SafetyDisclaimer);