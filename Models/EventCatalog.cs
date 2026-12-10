namespace EventEase.Models;

public static class EventCatalog
{
    public static IReadOnlyList<EventInfo> Events { get; } = Array.AsReadOnly(
    [
        new EventInfo(1, "Corporate Innovation Summit", new DateTime(2027, 3, 18), "Seattle, WA"),
        new EventInfo(2, "Spring Networking Social", new DateTime(2027, 4, 22), "Portland, OR"),
        new EventInfo(3, "Community Celebration", new DateTime(2027, 5, 15), "Austin, TX")
    ]);

    public static EventInfo? Find(int id) => Events.FirstOrDefault(e => e.Id == id);
}
