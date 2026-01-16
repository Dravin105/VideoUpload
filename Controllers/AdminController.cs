using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VideoUpload.Data;
using VideoUpload.Models;

namespace VideoUpload.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var totalVideos = await _context.Videos.CountAsync();
            var totalUsers = await _context.Users.CountAsync();
            var pendingReports = await _context.VideoReports
                .CountAsync(r => r.Status == ReportStatus.Pending);
            var pendingCommentReports = await _context.CommentReports
                .CountAsync(r => r.Status == ReportStatus.Pending);

            ViewBag.TotalVideos = totalVideos;
            ViewBag.TotalUsers = totalUsers;
            ViewBag.PendingReports = pendingReports;
            ViewBag.PendingCommentReports = pendingCommentReports;

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Videos()
        {
            var videos = await _context.Videos
                .Include(v => v.User)
                .OrderByDescending(v => v.CreatedAt)
                .ToListAsync();

            return View(videos);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteVideo(int id)
        {
            var video = await _context.Videos.FindAsync(id);
            if (video == null)
            {
                return NotFound();
            }

            _context.Videos.Remove(video);
            await _context.SaveChangesAsync();

            return RedirectToAction("Videos");
        }

        [HttpGet]
        public async Task<IActionResult> Users()
        {
            var users = await _context.Users
                .OrderByDescending(u => u.CreatedAt)
                .ToListAsync();

            return View(users);
        }

        [HttpPost]
        public async Task<IActionResult> BlockUser(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound();
            }

            // Lock user account
            await _userManager.SetLockoutEnabledAsync(user, true);
            await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow.AddYears(100));

            return RedirectToAction("Users");
        }

        [HttpPost]
        public async Task<IActionResult> UnblockUser(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound();
            }

            await _userManager.SetLockoutEndDateAsync(user, null);

            return RedirectToAction("Users");
        }

        [HttpGet]
        public async Task<IActionResult> Reports()
        {
            var videoReports = await _context.VideoReports
                .Include(r => r.Video)
                    .ThenInclude(v => v.User)
                .Include(r => r.Reporter)
                .Where(r => r.Status == ReportStatus.Pending)
                .OrderByDescending(r => r.ReportedAt)
                .ToListAsync();

            var commentReports = await _context.CommentReports
                .Include(r => r.Comment)
                    .ThenInclude(c => c.User)
                .Include(r => r.Reporter)
                .Where(r => r.Status == ReportStatus.Pending)
                .OrderByDescending(r => r.ReportedAt)
                .ToListAsync();

            ViewBag.VideoReports = videoReports;
            ViewBag.CommentReports = commentReports;

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ResolveReport(int id, string type, bool actionTaken)
        {
            if (type == "video")
            {
                var report = await _context.VideoReports.FindAsync(id);
                if (report != null)
                {
                    report.Status = actionTaken ? ReportStatus.Resolved : ReportStatus.Dismissed;
                    if (actionTaken && report.VideoId > 0)
                    {
                        var video = await _context.Videos.FindAsync(report.VideoId);
                        if (video != null)
                        {
                            _context.Videos.Remove(video);
                        }
                    }
                }
            }
            else if (type == "comment")
            {
                var report = await _context.CommentReports.FindAsync(id);
                if (report != null)
                {
                    report.Status = actionTaken ? ReportStatus.Resolved : ReportStatus.Dismissed;
                    if (actionTaken && report.CommentId > 0)
                    {
                        var comment = await _context.Comments.FindAsync(report.CommentId);
                        if (comment != null)
                        {
                            _context.Comments.Remove(comment);
                        }
                    }
                }
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Reports");
        }
    }
}
