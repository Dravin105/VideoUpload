using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VideoUpload.Models
{
    public class VideoLike
    {
        public int Id { get; set; }
        
        [Required]
        public int VideoId { get; set; }
        
        [ForeignKey("VideoId")]
        public virtual Video Video { get; set; } = null!;
        
        [Required]
        public string UserId { get; set; } = string.Empty;
        
        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; } = null!;
        
        [Required]
        public bool IsLike { get; set; } // true for like, false for dislike
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
