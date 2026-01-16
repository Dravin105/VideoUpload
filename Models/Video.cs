using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VideoUpload.Models
{
    public class Video
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [StringLength(5000)]
        public string? Description { get; set; }
        
        [Required]
        public string VideoPath { get; set; } = string.Empty;
        
        public string? ThumbnailPath { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Category { get; set; } = "General";
        
        public string? Tags { get; set; } // Comma-separated tags
        
        [Required]
        public PrivacyStatus Privacy { get; set; } = PrivacyStatus.Public;
        
        [Required]
        public string UserId { get; set; } = string.Empty;
        
        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; } = null!;
        
        public long ViewCount { get; set; } = 0;
        public long LikeCount { get; set; } = 0;
        public long DislikeCount { get; set; } = 0;
        public long CommentCount { get; set; } = 0;
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
        
        // Navigation properties
        public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public virtual ICollection<VideoLike> Likes { get; set; } = new List<VideoLike>();
        public virtual ICollection<VideoView> Views { get; set; } = new List<VideoView>();
        public virtual ICollection<PlaylistVideo> PlaylistVideos { get; set; } = new List<PlaylistVideo>();
        public virtual ICollection<VideoReport> Reports { get; set; } = new List<VideoReport>();
    }
    
    public enum PrivacyStatus
    {
        Public,
        Private,
        Unlisted
    }
}
