using System.ComponentModel.DataAnnotations;

namespace Sprint_1.DTO
{
    public class EventRequest : IValidatableObject
    {
        [Required]
        public required string Title { get; set; }
        public string Description { get; set; } = string.Empty;
        [Required]
        public required DateTime StartAt { get; set; } 
        [Required]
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
