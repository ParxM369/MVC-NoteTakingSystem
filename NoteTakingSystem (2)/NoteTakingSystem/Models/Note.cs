using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace NoteTakingSystem.Models
{
    public class Note
    {
        [Key]
        public int NoteId { get; set; }

        [Required(ErrorMessage = "Please enter a title")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter content")]
        public string Content { get; set; } = string.Empty;

        public string? ImagePath { get; set; }
        
        public bool IsGroupNote { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public int UserId { get; set; }

        [ForeignKey("UserId")]
        [ValidateNever]
        public virtual User? User { get; set; }

        public int CategoryId { get; set; }
    }
}