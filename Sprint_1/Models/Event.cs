using System.ComponentModel.DataAnnotations;

namespace Sprint_1.Models
{
    public record Event
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public string? Description { get; set; }
        public required DateTime StartAt { get; set; }
        public required DateTime EndAt { get; set; }
    }
}
