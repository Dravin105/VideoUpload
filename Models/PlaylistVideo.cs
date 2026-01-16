using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VideoUpload.Models
{
    public class PlaylistVideo
    {
        public int Id { get; set; }
        
        [Required]
        public int PlaylistId { get; set; }
        
        [ForeignKey("PlaylistId")]
        public virtual Playlist Playlist { get; set; } = null!;
        
        [Required]
        public int VideoId { get; set; }
        
        [ForeignKey("VideoId")]
        public virtual Video Video { get; set; } = null!;
        
        public int Position { get; set; } = 0;
        
        public DateTime AddedAt { get; set; } = DateTime.Now;
    }
}
