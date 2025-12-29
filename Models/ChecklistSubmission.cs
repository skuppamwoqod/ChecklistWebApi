using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChecklistWebApi.Models
{
    public class ChecklistSubmission
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public required string ChecklistId { get; set; }
        public string? Data { get; set; }
        public string? SubmittedBy { get; set; }
        public DateTime SubmittedDate { get; set; } = DateTime.UtcNow;
        public decimal Version { get; set; }

    }
}
