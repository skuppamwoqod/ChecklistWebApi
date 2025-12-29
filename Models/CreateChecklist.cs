using System.ComponentModel.DataAnnotations;

namespace ChecklistWebApi.Models
{
    public class Checklists
    {
        [Key]
        public required string ChecklistId { get; set; }
        public required string ChecklistName { get; set; }
        public string? Json { get; set; } 
        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? Department { get; set; } = string.Empty;
        public string? Category { get; set; } = string.Empty;
        public string? SubCategory { get; set; } = string.Empty;
        public decimal Version { get; set; }
        public bool IsActive { get; set; }
    }
   
}
