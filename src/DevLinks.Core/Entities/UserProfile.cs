namespace DevLinks.Core.Entities;

public sealed class UserProfile
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string? DisplayEmail { get; private set; }
    public string? AvatarUrl { get; private set; }
    public DateTimeOffset UpdatedAtUtc { get; private set; }

    public AppUser? User { get; private set; }

    private UserProfile()
    {

    }

    public static UserProfile Create(
      Guid userId,
      string firstName = "",
      string lastName = "",
      string? displayEmail = null
    )
    {
        return new UserProfile
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            FirstName = firstName,
            LastName = lastName,
            DisplayEmail = displayEmail,
            UpdatedAtUtc = DateTimeOffset.UtcNow
        };
    }

    public void UpdateDetails(string firstName, string lastName, string? displayEmail)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(firstName);
        ArgumentException.ThrowIfNullOrWhiteSpace(lastName);

        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        DisplayEmail = string.IsNullOrWhiteSpace(displayEmail) ? null : displayEmail.Trim();
        UpdatedAtUtc = DateTimeOffset.UtcNow;
    }

    public void UpdateAvatar(string avatarUrl)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(avatarUrl);

        AvatarUrl = avatarUrl.Trim();
        UpdatedAtUtc = DateTimeOffset.UtcNow;
    }

}
