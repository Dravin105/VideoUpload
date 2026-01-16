using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VideoUpload.Models
{
    public class VideoReport
    {
        public int Id { get; set; }
        
        [Required]
        public int VideoId { get; set; }
        
        [ForeignKey("VideoId")]
        public virtual Video Video { get; set; } = null!;
        
        [Required]
        public string ReporterId { get; set; } = string.Empty;
        
        [ForeignKey("ReporterId")]
        public virtual ApplicationUser Reporter { get; set; } = null!;
        
        [Required]
        [StringLength(500)]
        public string Reason { get; set; } = string.Empty;
        
        [StringLength(1000)]
        public string? Description { get; set; }
        
        public ReportStatus Status { get; set; } = ReportStatus.Pending;
        
        public DateTime ReportedAt { get; set; } = DateTime.Now;
    }
    
    public enum ReportStatus
    {
        Pending,
        UnderReview,
        Resolved,
        Dismissed
    }
}
