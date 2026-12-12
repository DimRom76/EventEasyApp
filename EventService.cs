public class EventService
{
    private List<Event> _events = new()
    {
        new()
        {
            Id = 1,
            Name = "Tech Conference",
            Date = new DateTime(2027, 3, 15),
            Location = "New York"
        },
        new()
        {
            Id = 2,
            Name = "Networking Night",
            Date = new DateTime(2027, 4, 10),
            Location = "Chicago"
        }
    };

    public List<Event> Events => _events;

    public List<EventRegistration> Registrations { get; set; } = new List<EventRegistration>();
}