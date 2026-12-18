using DevLinks.Core.Entities;
using DevLinks.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;

public sealed class UserProfilePersistenceTests : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("postgres:16-alpine")
    .Build();

    public async Task InitializeAsync()
    {
        await _container.StartAsync();

        await using var context = CreateContext();
        await context.Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        await _container.DisposeAsync();
    }

    private AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
        .UseNpgsql(_container.GetConnectionString())
        .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task InitialMigration_ShouldCreateUniqueProfileRelationship()
    {
        await using var context = CreateContext();
        var profileEntity = context.Model.FindEntityType(typeof(UserProfile));
        Assert.NotNull(profileEntity);

        var userIdProperty = profileEntity.FindProperty(nameof(UserProfile.UserId));
        Assert.NotNull(userIdProperty);

        var index = profileEntity.GetIndexes()
        .Single(candidate => candidate.Properties.Any(
          property => property.Name == nameof(UserProfile.UserId)));

        Assert.True(index.IsUnique);
        Assert.True(userIdProperty.IsNullable == false);

        var foreignKey = profileEntity.GetForeignKeys()
        .Single(candidate => candidate.Properties.Contains(userIdProperty));

        Assert.Equal(DeleteBehavior.Cascade, foreignKey.DeleteBehavior);

    }


    [Fact]
    public async Task Create_ShouldPersistBlankProfileLinkedToUser()
    {
        await using var context = CreateContext();

        var user = AppUser.Create("dev@example.com", "devuser");
        var profile = UserProfile.Create(user.Id);

        context.Users.Add(user);
        context.Profiles.Add(profile);
        await context.SaveChangesAsync();

        var storedProfile = await context.Profiles
          .AsNoTracking()
          .SingleAsync(candidate => candidate.UserId == user.Id);

        Assert.Equal(string.Empty, storedProfile.FirstName);
        Assert.Equal(string.Empty, storedProfile.LastName);
        Assert.Null(storedProfile.DisplayEmail);
        Assert.Null(storedProfile.AvatarUrl);
        Assert.Equal(TimeSpan.Zero, storedProfile.UpdatedAtUtc.Offset);
    }

    [Fact]
    public async Task DeleteUser_ShouldCascadeDeleteProfile()
    {
        await using var context = CreateContext();

        var user = AppUser.Create("delete@example.com", "deleteuser");
        var profile = UserProfile.Create(user.Id);

        context.Users.Add(user);
        context.Profiles.Add(profile);
        await context.SaveChangesAsync();

        context.Users.Remove(user);
        await context.SaveChangesAsync();

        Assert.False(
          await context.Profiles
          .AnyAsync(candidate => candidate.UserId == user.Id)
        );
    }

}
