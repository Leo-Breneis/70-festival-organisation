using AppServices;
using Microsoft.EntityFrameworkCore;
using TestInfrastructure;

namespace AppServicesTests;

public class DatabaseTestsWithClassFixture(DatabaseFixture fixture)
    : IClassFixture<DatabaseFixture>
{
    [Fact]
    public async Task CanAddAndRetrieveArtist()
    {
        // Arrange & Act
        Guid artistId;
        await using (var context = new ApplicationDataContext(fixture.Options))
        {
            var artist = new Artist 
            { 
                Name = "Test Artist", 
                Description = "A test artist",
                Adult = true
            };
            context.Artists.Add(artist);
            await context.SaveChangesAsync();
            artistId = artist.Id;
        }

        // Assert
        await using (var context = new ApplicationDataContext(fixture.Options))
        {
            var artist = await context.Artists.FindAsync(artistId);
            Assert.NotNull(artist);
            Assert.Equal("Test Artist", artist.Name);
            Assert.True(artist.Adult);
        }
    }
}
