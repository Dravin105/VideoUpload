using Microsoft.AspNetCore.Identity;

namespace VideoUpload.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? DisplayName { get; set; }
        public string? ChannelName { get; set; }
        public string? ChannelDescription { get; set; }
        public string? ProfilePicture { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        // Navigation properties
        public virtual ICollection<Video> Videos { get; set; } = new List<Video>();
        public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public virtual ICollection<Subscription> Subscribers { get; set; } = new List<Subscription>();
        public virtual ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
        public virtual ICollection<Playlist> Playlists { get; set; } = new List<Playlist>();
        public virtual ICollection<VideoLike> VideoLikes { get; set; } = new List<VideoLike>();
        public virtual ICollection<CommentLike> CommentLikes { get; set; } = new List<CommentLike>();
        public virtual ICollection<VideoReport> VideoReports { get; set; } = new List<VideoReport>();
        public virtual ICollection<CommentReport> CommentReports { get; set; } = new List<CommentReport>();
    }
}
