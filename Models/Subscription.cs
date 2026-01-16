using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VideoUpload.Models
{
    public class Subscription
    {
        public int Id { get; set; }
        
        [Required]
        public string SubscriberId { get; set; } = string.Empty;
        
        [ForeignKey("SubscriberId")]
        public virtual ApplicationUser Subscriber { get; set; } = null!;
        
        [Required]
        public string ChannelId { get; set; } = string.Empty;
        
        [ForeignKey("ChannelId")]
        public virtual ApplicationUser Channel { get; set; } = null!;
        
        public bool NotificationsEnabled { get; set; } = true;
        
        public DateTime SubscribedAt { get; set; } = DateTime.Now;
    }
}
