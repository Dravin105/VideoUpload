using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VideoUpload.Models
{
    public class Comment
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
        [StringLength(2000)]
        public string Content { get; set; } = string.Empty;
        
        public int? ParentCommentId { get; set; }
        
        [ForeignKey("ParentCommentId")]
        public virtual Comment? ParentComment { get; set; }
        
        public virtual ICollection<Comment> Replies { get; set; } = new List<Comment>();
        
        public long LikeCount { get; set; } = 0;
        public bool IsPinned { get; set; } = false;
        public bool IsEdited { get; set; } = false;
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
        
        // Navigation properties
        public virtual ICollection<CommentLike> Likes { get; set; } = new List<CommentLike>();
        public virtual ICollection<CommentReport> Reports { get; set; } = new List<CommentReport>();
    }
}
