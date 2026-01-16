using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VideoUpload.Data;
using VideoUpload.Models;

namespace VideoUpload.Controllers
{
    [Authorize]
    public class ReportController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ReportController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Video(int videoId, string reason, string? description)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }

            var video = await _context.Videos.FindAsync(videoId);
            if (video == null)
            {
                return NotFound();
            }

            // Check if already reported by this user
            var existingReport = await _context.VideoReports
                .FirstOrDefaultAsync(vr => vr.VideoId == videoId && vr.ReporterId == user.Id);

            if (existingReport != null)
            {
                return Json(new { success = false, message = "You have already reported this video." });
            }

            var report = new VideoReport
            {
                VideoId = videoId,
                ReporterId = user.Id,
                Reason = reason,
                Description = description,
                Status = ReportStatus.Pending,
                ReportedAt = DateTime.Now
            };

            _context.VideoReports.Add(report);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Video reported successfully." });
        }
    }
}
