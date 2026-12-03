using Sprint_1.DTO;
using Sprint_1.Models;
using Sprint_1.Services.Interfaces;

namespace Sprint_1.Services
{
    public class EventService : IEventService
    {
        private readonly List<Event> events = [];
        private int currentId = 1;
        public List<Event> Events { get => events; }

        public List<Event> GetAllEvents()
        {
            return Events;
        }
        public Event? GetEventById(int id)
        {
            var @event = Events.Find(e => e.Id == id);
            return @event;
        }
        public Event? AddEvent(EventRequest @event)
        {
            if (Events.Any(e =>
                e.Title == @event.Title &&
                e.StartAt == @event.StartAt &&
                e.EndAt == @event.EndAt &&
                e.Description == @event.Description)) return null;
            var newEvent = new Event() { EndAt = @event.EndAt, StartAt = @event.StartAt, Title = @event.Title, Description = @event.Description, Id = currentId++ };
            Events.Add(newEvent);
            return (newEvent);
        }
        public bool DeleteEvent(int id)
        {
            if(Events.RemoveAll(x => x.Id == id) > 0) return true;
            return false;
        }
        public bool UpdateEvent(int id, EventRequest @event)
        {
            if (Events.FindIndex(x => x.Id == id) is not -1 and var index)
            {
                Events[index].Title = @event.Title;
                Events[index].Description = @event.Description;
                Events[index].StartAt = @event.StartAt;
                Events[index].EndAt = @event.EndAt;
                return true;
            }
            return false;
        }
    }
}
