using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace Mission06_Skyles.Models
{
    public class MovieEntry
    {
        [Key]
        [Required]
        public int MovieId { get; set; }
        [Required]
        public string Category { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        [Range(1888,2200, ErrorMessage = "Please enter a valid year")]
        public int Year { get; set; }
        [Required]
        public string Director { get; set; }
        [Required]
        public string Rating { get; set; }
        public bool? Edited { get; set; }
        public string? LentTo { get; set; }

        [MaxLength(25, ErrorMessage = "Note cannot exceed 25 characters")]
        public string? Notes { get; set; }
    }
}