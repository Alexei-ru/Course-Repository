using System.ComponentModel.DataAnnotations;

namespace Sprint_1.Models
{
    public record Event : IValidatableObject
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public string? Description { get; set; }
        public required DateTime StartAt { get; set; }
        public required DateTime EndAt { get; set; }
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (EndAt <= StartAt)
            {
                yield return new ValidationResult(
                    "Дата окончания должна быть позже даты начала.",
                    [nameof(EndAt)]
                );
            }
        }
    }
}
