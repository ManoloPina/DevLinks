using System.Runtime.CompilerServices;
using DevLinks.Core.Entities;


public class UserProfileTests
{
    [Fact]
    public void Create_ShouldCreateBlankProfileWithUtcTimestamp()
    {
        var userId = Guid.NewGuid();

        var profile = UserProfile.Create(userId);

        Assert.NotEqual(Guid.Empty, profile.Id);
        Assert.Equal(string.Empty, profile.FirstName);
        Assert.Equal(string.Empty, profile.LastName);
        Assert.Null(profile.DisplayEmail);
        Assert.Null(profile.AvatarUrl);
        Assert.Equal(TimeSpan.Zero, profile.UpdatedAtUtc.Offset);
    }

    [Fact]
    public void Create_ShouldGenerateUniqueId()
    {
        var first = UserProfile.Create(Guid.NewGuid());
        var second = UserProfile.Create(Guid.NewGuid());

        Assert.NotEqual(Guid.Empty, first.Id);
        Assert.NotEqual(first.Id, second.Id);
    }

    [Fact]
    public void UpdateDetails_ShouldTrimValuesAndRejectBlankName()
    {
        var profile = UserProfile.Create(Guid.NewGuid());
        Assert.Throws<ArgumentException>(
        () => profile.UpdateDetails(" ", "Wright", "public@example.com"));

        profile.UpdateDetails("  Ben  ", "  Wright ", "  public@example.com  ");

        Assert.Equal("Ben", profile.FirstName);
        Assert.Equal("Wright", profile.LastName);
        Assert.Equal("public@example.com", profile.DisplayEmail);
        Assert.Equal(TimeSpan.Zero, profile.UpdatedAtUtc.Offset);
    }
}
