using Microsoft.AspNetCore.Mvc;
using Sprint_1.DTO;
using Sprint_1.Models;
using Sprint_1.Services.Interfaces;

namespace Sprint_1.Controllers
{
    [ApiController]
    [Route("api_event/[controller]")]
    public class EventController (IEventService service) : ControllerBase
    {
        readonly IEventService _service = service;
        [HttpGet]
        public IActionResult GetEvents()
        {
            return Ok(_service.GetAllEvents());
        }
        [HttpGet("{index:int}")]
        public IActionResult GetEvent(int index)
        {
            return Ok(_service.GetEventById(index));
        }
        [HttpPost]
        public IActionResult CreateEvent([FromBody]CU_Request @event)
        {
            if(_service.AddEvent(@event))return Created();
            return Conflict(new { message = "Такое же событие уже существует." });
        }
        [HttpPut("{index:int}")]
        public IActionResult UpdateEvent(int index, [FromBody]CU_Request @event)
        {
            if(_service.UpdateEvent(index, @event)) return NoContent();
            return NotFound(new { message = "Событие не найдено" });
        }
        [HttpDelete("{index:int}")]
        public IActionResult DeleteEvent(int index)
        {
            if(_service.DeleteEvent(index)) return NoContent();
            return NotFound(new { message = "Событие не найдено" });
        }
    }
}
