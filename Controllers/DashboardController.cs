using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VideoUpload.Data;
using VideoUpload.Models;

namespace VideoUpload.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DashboardController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }

            var videos = await _context.Videos
                .Where(v => v.UserId == user.Id)
                .OrderByDescending(v => v.CreatedAt)
                .ToListAsync();

            var totalViews = videos.Sum(v => v.ViewCount);
            var totalLikes = videos.Sum(v => v.LikeCount);
            var totalComments = await _context.Comments
                .CountAsync(c => c.Video.UserId == user.Id);

            var subscriberCount = await _context.Subscriptions
                .CountAsync(s => s.ChannelId == user.Id);

            var topVideos = videos
                .OrderByDescending(v => v.ViewCount)
                .Take(10)
                .ToList();

            var model = new DashboardViewModel
            {
                TotalViews = totalViews,
                TotalLikes = totalLikes,
                TotalComments = totalComments,
                SubscriberCount = subscriberCount,
                TotalVideos = videos.Count,
                TopVideos = topVideos,
                RecentVideos = videos.Take(10).ToList()
            };

            return View(model);
        }
    }

    public class DashboardViewModel
    {
        public long TotalViews { get; set; }
        public long TotalLikes { get; set; }
        public int TotalComments { get; set; }
        public int SubscriberCount { get; set; }
        public int TotalVideos { get; set; }
        public List<Video> TopVideos { get; set; } = new();
        public List<Video> RecentVideos { get; set; } = new();
    }
}
