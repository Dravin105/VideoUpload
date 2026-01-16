using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VideoUpload.Models
{
    public class CommentLike
    {
        public int Id { get; set; }
        
        [Required]
        public int CommentId { get; set; }
        
        [ForeignKey("CommentId")]
        public virtual Comment Comment { get; set; } = null!;
        
        [Required]
        public string UserId { get; set; } = string.Empty;
        
        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; } = null!;
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
