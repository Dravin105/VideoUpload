using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VideoUpload.Models
{
    public class VideoView
    {
        public int Id { get; set; }
        
        [Required]
        public int VideoId { get; set; }
        
        [ForeignKey("VideoId")]
        public virtual Video Video { get; set; } = null!;
        
        [Required]
        public string UserId { get; set; } = string.Empty; // Can be anonymous user ID or authenticated user ID
        
        public string? IpAddress { get; set; }
        public string? UserAgent { get; set; }
        
        public DateTime ViewedAt { get; set; } = DateTime.Now;
    }
}
