using System.ComponentModel.DataAnnotations;

namespace Diaryapp.Models
{
    public class Diary
    {
        
        public int Id { get; set; }
        [Required] 
        public string Title { get; set; }=string.Empty;
        [Required]
        public string? Content { get; set; } = string.Empty;
        [Required]
        public DateTime CreatedAt { get; set; }= DateTime.Now;
    }
}
