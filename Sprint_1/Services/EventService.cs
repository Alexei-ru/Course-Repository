using Microsoft.AspNetCore.Components.Web;
using Sprint_1.Models;
using Sprint_1.Services.Interfaces;

namespace Sprint_1.Services
{
    public class EventService : IEventService
    {
        private List<Event> events = [];

        public List<Event> Events { get => events; set => events = value; }

        public List<Event> GetAllEvents()
        {
            return Events;
        }
        public Event? GetEventById(int id)
        {
            var @event = Events.Find(e => e.Id == id);
            return @event;
        }
        public bool AddEvent(Event @event)
        {
            if (Events.Contains(@event)) return false;
            Events.Add(@event);
            return true;
        }
        public bool DeleteEvent(int id)
        {
            if(Events.RemoveAll(x => x.Id == id) > 0) return true;
            return false;
        }
        public bool UpdateEvent(int id, Event @event)
        {
            if (Events.FindIndex(x => x.Id == id) is not -1 and var index)
            {
                Events[index] = @event;
                return true;
            }
            return false;
        }
    }
}
