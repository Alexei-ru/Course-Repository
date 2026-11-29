using Sprint_1.Models;

namespace Sprint_1.Services.Interfaces
{
    public interface IEventService
    {
        List<Event>? GetAllEvents();
        Event? GetEventById(int id);
        bool AddEvent(Event @event);
        bool UpdateEvent(int id, Event @event);
        bool DeleteEvent(int id);
    }
}
