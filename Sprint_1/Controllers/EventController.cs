using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Sprint_1.DTO;
using Sprint_1.Models;
using Sprint_1.Services.Interfaces;

namespace Sprint_1.Controllers
{
    [ApiController]
    [Route("events")]
    public class EventController (IEventService service) : ControllerBase
    {
        readonly IEventService _service = service;
        [HttpGet]
        [ProducesResponseType(typeof(Event), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof (string), StatusCodes.Status404NotFound)]
        public IActionResult GetEvents()
        {
            if (_service.GetAllEvents() is {Count: > 0 } ev) return Ok(ev);
            return NotFound(new { message = "События не найдены" });
        }
        [HttpGet("{index:int}")]
        [ProducesResponseType(typeof(Event), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        public IActionResult GetEvent(int index)
        {
            if(_service.GetEventById(index) is { } ev) return Ok(ev);
            return NotFound(new { message = "Событие не найдено" });
        }
        [HttpPost]
        [ProducesResponseType(typeof(Event), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(string), StatusCodes.Status409Conflict)]
        public IActionResult CreateEvent([FromBody]EventRequest @event)
        {
            if (_service.AddEvent(@event) is { } ev) return CreatedAtAction(nameof(GetEvent), new { index = ev.Id }, ev);
            return Conflict(new { message = "Такое же событие уже существует." });
        }
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [HttpPut("{index:int}")]
        public IActionResult UpdateEvent(int index, [FromBody]EventRequest @event)
        {
            if(_service.UpdateEvent(index, @event)) return NoContent();
            return NotFound(new { message = "Событие не найдено" });
        }
        [HttpDelete("{index:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        public IActionResult DeleteEvent(int index)
        {
            if(_service.DeleteEvent(index)) return NoContent();
            return NotFound(new { message = "Событие не найдено" });
        }
    }
}
