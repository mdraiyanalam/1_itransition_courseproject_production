using System.ComponentModel.DataAnnotations;

namespace talentacquisition_jobplacement.Models
{
    public class Position
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        [StringLength(2000, ErrorMessage = "Description cannot exceed 2000 characters")]
        public string Description { get; set; } = string.Empty;

        public List<PositionAttribute> Attributes { get; set; } = new();

        public string CreatedByUserId { get; set; } = string.Empty;

        // Optimistic Locking
        [ConcurrencyCheck]
        public int Version { get; set; } = 0;
    }
}