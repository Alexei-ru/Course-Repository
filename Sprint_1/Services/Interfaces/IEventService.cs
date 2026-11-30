using Sprint_1.DTO;
using Sprint_1.Models;

namespace Sprint_1.Services.Interfaces
{
    public interface IEventService
    {
        List<Event>? GetAllEvents();
        Event? GetEventById(int id);
        bool AddEvent(CU_Request @event);
        bool UpdateEvent(int id, CU_Request @event);
        bool DeleteEvent(int id);
    }
}
