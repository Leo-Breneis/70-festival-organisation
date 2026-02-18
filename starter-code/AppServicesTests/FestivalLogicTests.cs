using AppServices;
using Microsoft.EntityFrameworkCore;
using TestInfrastructure;

namespace AppServicesTests;

public class FestivalLogicTests(DatabaseFixture fixture) : IClassFixture<DatabaseFixture>
{
    [Fact]
    public async Task IsArtistAvailable_ShouldReturnsFalse_WhenConflictExists()
    {
        // Arrange
        var artistId = Guid.NewGuid();
        var begin = DateTime.Today.AddHours(14); // 14:00
        var end = begin.AddHours(2); // 16:00
        
        await using (var context = new ApplicationDataContext(fixture.Options))
        {
            context.Events.Add(new Event 
            { 
                Id = Guid.NewGuid(),
                ArtistId = artistId,
                Begin = begin,
                End = end,
                StageId = Guid.NewGuid(),
                Type = EventType.Performance
            });
            await context.SaveChangesAsync();
        }

        // Act
        bool isAvailable;
        await using (var context = new ApplicationDataContext(fixture.Options))
        {
            var logic = new FestivalLogic(context);
            // Check for overlap: 15:00 - 17:00
            isAvailable = await logic.IsArtistAvailableAsync(artistId, begin.AddHours(1), begin.AddHours(3));
        }

        // Assert
        Assert.False(isAvailable);
    }

    [Fact]
    public async Task IsStageAvailable_ShouldEnforce15MinChangeover()
    {
        // Arrange
        var stageId = Guid.NewGuid();
        var eventEnd = DateTime.Today.AddHours(14); // Ends at 14:00
        
        await using (var context = new ApplicationDataContext(fixture.Options))
        {
            context.Events.Add(new Event 
            { 
                Id = Guid.NewGuid(),
                StageId = stageId,
                Begin = eventEnd.AddHours(-1),
                End = eventEnd,
                ArtistId = Guid.NewGuid(),
                Type = EventType.Performance
            });
            await context.SaveChangesAsync();
        }

        // Act
        bool isAvailable;
        await using (var context = new ApplicationDataContext(fixture.Options))
        {
            var logic = new FestivalLogic(context);
            // Try to book at 14:10 (only 10 mins gap)
            isAvailable = await logic.IsStageAvailableAsync(stageId, eventEnd.AddMinutes(10), eventEnd.AddMinutes(70));
        }

        // Assert
        Assert.False(isAvailable, "Should fail because gap is less than 15 mins");
    }

     [Fact]
    public async Task DoesArtistHaveRecoveryTime_ShouldEnforce60MinRest()
    {
        // Arrange
        var artistId = Guid.NewGuid();
        var eventEnd = DateTime.Today.AddHours(14); // Ends at 14:00
        
        await using (var context = new ApplicationDataContext(fixture.Options))
        {
            context.Events.Add(new Event 
            { 
                Id = Guid.NewGuid(),
                ArtistId = artistId,
                Begin = eventEnd.AddHours(-1),
                End = eventEnd,
                StageId = Guid.NewGuid(),
                Type = EventType.Performance
            });
            await context.SaveChangesAsync();
        }

        // Act
        bool hasRecovery;
        await using (var context = new ApplicationDataContext(fixture.Options))
        {
            var logic = new FestivalLogic(context);
            // Try to book next performance at 14:45 (only 45 mins rest)
            hasRecovery = await logic.DoesArtistHaveRecoveryTimeAsync(artistId, eventEnd.AddMinutes(45), eventEnd.AddMinutes(105));
        }

        // Assert
        Assert.False(hasRecovery, "Should fail because rest is less than 60 mins");
    }
}
