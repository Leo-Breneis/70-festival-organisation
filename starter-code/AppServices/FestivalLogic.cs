using Microsoft.EntityFrameworkCore;

namespace AppServices;

public interface IFestivalLogic
{
    Task<bool> IsArtistAvailableAsync(Guid artistId, DateTime start, DateTime end, Guid? excludeEventId = null);
    Task<bool> IsStageAvailableAsync(Guid stageId, DateTime start, DateTime end, Guid? excludeEventId = null);
    Task<bool> DoesArtistHaveRecoveryTimeAsync(Guid artistId, DateTime start, DateTime end, Guid? excludeEventId = null);
    bool IsWithinFestivalHours(DateTime start, DateTime end);
    bool IsSoundcheckValid(Event soundcheck, Event performance);
}

public class FestivalLogic(ApplicationDataContext db) : IFestivalLogic
{
    public Task<bool> IsArtistAvailableAsync(Guid artistId, DateTime start, DateTime end, Guid? excludeEventId = null)
    {
        // TODO: An artist cannot be at two different stages at the same time (mind featuring-performances)
        throw new NotImplementedException();
    }

    public Task<bool> IsStageAvailableAsync(Guid stageId, DateTime start, DateTime end, Guid? excludeEventId = null)
    {
        // TODO: There must be at least 15 minutes of empty time between events on the same stage
        throw new NotImplementedException();
    }

    public Task<bool> DoesArtistHaveRecoveryTimeAsync(Guid artistId, DateTime start, DateTime end, Guid? excludeEventId = null)
    {
        // TODO: An artist must have at least 60 minutes of rest between performances (mind featuring-performances)
        throw new NotImplementedException();
    }

    public bool IsWithinFestivalHours(DateTime start, DateTime end)
    {
        // TODO: No event may start before 10:00 AM or end after 03:00 AM
        throw new NotImplementedException();
    }

    public bool IsSoundcheckValid(Event soundcheck, Event performance)
    {
        // TODO: Every performance must be preceded by a soundcheck (max 12h before, min 30min duration, must end before performance begins)
        throw new NotImplementedException();
    }
}
