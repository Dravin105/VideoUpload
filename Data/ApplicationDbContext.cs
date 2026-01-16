using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VideoUpload.Models;

namespace VideoUpload.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Video> Videos { get; set; }
        public DbSet<VideoLike> VideoLikes { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<CommentLike> CommentLikes { get; set; }
        public DbSet<VideoView> VideoViews { get; set; }
        public DbSet<Subscription> Subscriptions { get; set; }
        public DbSet<Playlist> Playlists { get; set; }
        public DbSet<PlaylistVideo> PlaylistVideos { get; set; }
        public DbSet<VideoReport> VideoReports { get; set; }
        public DbSet<CommentReport> CommentReports { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // VideoLike - Unique constraint (one like/dislike per user per video)
            builder.Entity<VideoLike>()
                .HasIndex(vl => new { vl.VideoId, vl.UserId })
                .IsUnique();

            // CommentLike - Unique constraint (one like per user per comment)
            builder.Entity<CommentLike>()
                .HasIndex(cl => new { cl.CommentId, cl.UserId })
                .IsUnique();

            // Subscription - Unique constraint (one subscription per user per channel)
            builder.Entity<Subscription>()
                .HasIndex(s => new { s.SubscriberId, s.ChannelId })
                .IsUnique();

            // PlaylistVideo - Unique constraint (one video per playlist position)
            builder.Entity<PlaylistVideo>()
                .HasIndex(pv => new { pv.PlaylistId, pv.VideoId })
                .IsUnique();

            // VideoView - Index for performance
            builder.Entity<VideoView>()
                .HasIndex(vv => new { vv.VideoId, vv.UserId });

            // Comment - Self-referencing relationship for replies
            builder.Entity<Comment>()
                .HasOne(c => c.ParentComment)
                .WithMany(c => c.Replies)
                .HasForeignKey(c => c.ParentCommentId)
                .OnDelete(DeleteBehavior.Restrict);

            // Comment - Relationship with Video (NO ACTION to avoid cascade path conflicts)
            builder.Entity<Comment>()
                .HasOne(c => c.Video)
                .WithMany(v => v.Comments)
                .HasForeignKey(c => c.VideoId)
                .OnDelete(DeleteBehavior.Restrict);

            // PlaylistVideo - Relationship with Video (NO ACTION to avoid cascade path conflicts)
            builder.Entity<PlaylistVideo>()
                .HasOne(pv => pv.Video)
                .WithMany(v => v.PlaylistVideos)
                .HasForeignKey(pv => pv.VideoId)
                .OnDelete(DeleteBehavior.Restrict);

            // VideoLike - Relationship with Video (NO ACTION to avoid cascade path conflicts)
            builder.Entity<VideoLike>()
                .HasOne(vl => vl.Video)
                .WithMany(v => v.Likes)
                .HasForeignKey(vl => vl.VideoId)
                .OnDelete(DeleteBehavior.Restrict);

            // VideoView - Relationship with Video (NO ACTION to avoid cascade path conflicts)
            builder.Entity<VideoView>()
                .HasOne(vv => vv.Video)
                .WithMany(v => v.Views)
                .HasForeignKey(vv => vv.VideoId)
                .OnDelete(DeleteBehavior.Restrict);

            // VideoReport - Relationship with Video (NO ACTION to avoid cascade path conflicts)
            builder.Entity<VideoReport>()
                .HasOne(vr => vr.Video)
                .WithMany(v => v.Reports)
                .HasForeignKey(vr => vr.VideoId)
                .OnDelete(DeleteBehavior.Restrict);

            // CommentLike - Relationship with Comment (NO ACTION to avoid cascade path conflicts)
            builder.Entity<CommentLike>()
                .HasOne(cl => cl.Comment)
                .WithMany(c => c.Likes)
                .HasForeignKey(cl => cl.CommentId)
                .OnDelete(DeleteBehavior.Restrict);

            // CommentReport - Relationship with Comment (NO ACTION to avoid cascade path conflicts)
            builder.Entity<CommentReport>()
                .HasOne(cr => cr.Comment)
                .WithMany(c => c.Reports)
                .HasForeignKey(cr => cr.CommentId)
                .OnDelete(DeleteBehavior.Restrict);

            // Subscription - Configure relationships with ApplicationUser
            builder.Entity<Subscription>()
                .HasOne(s => s.Subscriber)
                .WithMany(u => u.Subscriptions)
                .HasForeignKey(s => s.SubscriberId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Subscription>()
                .HasOne(s => s.Channel)
                .WithMany(u => u.Subscribers)
                .HasForeignKey(s => s.ChannelId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
