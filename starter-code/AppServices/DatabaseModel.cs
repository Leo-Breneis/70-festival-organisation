namespace AppServices;

public class Artist
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool Adult { get; set; }
    public string Description { get; set; } = string.Empty;
}

public class Stage
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public enum EventType
{
    Soundcheck,
    Performance,
    FeaturingPerformance
}

public class Event
{
    public Guid Id { get; set; }
    public EventType Type { get; set; }
    public Guid ArtistId { get; set; }
    public Artist? Artist { get; set; }
    public DateTime Begin { get; set; }
    public DateTime End { get; set; }
    public Guid StageId { get; set; }
    public Stage? Stage { get; set; }
}
