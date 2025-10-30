// Services/EventService.cs
using EventEasy.Models;

public class EventService
{
    private List<Event> _events = new()
    {
        new Event { Id = 1, Name = "Tech Meetup", Date = DateTime.Today.AddDays(10), Location = "Sofia" },
        new Event { Id = 2, Name = "Startup Pitch", Date = DateTime.Today.AddDays(20), Location = "Plovdiv" }
    };

    public Task<List<Event>> GetEventsAsync() => Task.FromResult(_events);

    public Task<Event?> GetEventByIdAsync(int id) =>
        Task.FromResult(_events.FirstOrDefault(e => e.Id == id));

    public Task CreateEventAsync(Event evt)
    {
        evt.Id = _events.Max(e => e.Id) + 1;
        _events.Add(evt);
        return Task.CompletedTask;
    }

    public Task UpdateEventAsync(Event evt)
    {
        var index = _events.FindIndex(e => e.Id == evt.Id);
        if (index != -1) _events[index] = evt;
        return Task.CompletedTask;
    }

    public Task DeleteEventAsync(int id)
    {
        var evt = _events.FirstOrDefault(e => e.Id == id);
        if (evt != null)
        {
            _events.Remove(evt);
        }
        return Task.CompletedTask;
    }

}
