using System.ComponentModel.DataAnnotations;

namespace NoteTakingSystem.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }
        [Required]
        public string CategoryName { get; set; }
        public int UserId { get; set; }
    }
}