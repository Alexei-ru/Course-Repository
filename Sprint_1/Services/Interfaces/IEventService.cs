using Sprint_1.DTO;
using Sprint_1.Models;

namespace Sprint_1.Services.Interfaces
{
    public interface IEventService
    {
        List<Event> GetAllEvents();
        Event? GetEventById(int id);
        Event? AddEvent(EventRequest @event);
        bool UpdateEvent(int id, EventRequest @event);
        bool DeleteEvent(int id);
    }
}
