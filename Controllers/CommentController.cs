using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VideoUpload.Data;
using VideoUpload.Models;

namespace VideoUpload.Controllers
{
    [Authorize]
    public class CommentController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CommentController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int videoId, string content, int? parentCommentId = null)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                return BadRequest("Comment content cannot be empty.");
            }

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

            var comment = new Comment
            {
                VideoId = videoId,
                UserId = user.Id,
                Content = content,
                ParentCommentId = parentCommentId,
                CreatedAt = DateTime.Now
            };

            _context.Comments.Add(comment);
            video.CommentCount++;
            await _context.SaveChangesAsync();

            // Load user for response
            await _context.Entry(comment).Reference(c => c.User).LoadAsync();

            return Json(new
            {
                success = true,
                comment = new
                {
                    id = comment.Id,
                    content = comment.Content,
                    userName = comment.User.DisplayName ?? comment.User.UserName,
                    createdAt = comment.CreatedAt.ToString("g"),
                    likeCount = comment.LikeCount
                }
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, string content)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                return BadRequest("Comment content cannot be empty.");
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }

            var comment = await _context.Comments.FindAsync(id);
            if (comment == null || comment.UserId != user.Id)
            {
                return Forbid();
            }

            comment.Content = content;
            comment.IsEdited = true;
            comment.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }

            var comment = await _context.Comments
                .Include(c => c.Video)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (comment == null)
            {
                return NotFound();
            }

            // Allow deletion if user is comment owner or video owner
            if (comment.UserId != user.Id && comment.Video.UserId != user.Id)
            {
                return Forbid();
            }

            // Decrease comment count
            if (comment.ParentCommentId == null)
            {
                comment.Video.CommentCount = Math.Max(0, comment.Video.CommentCount - 1);
            }

            _context.Comments.Remove(comment);
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> Like(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }

            var comment = await _context.Comments.FindAsync(id);
            if (comment == null)
            {
                return NotFound();
            }

            var existingLike = await _context.CommentLikes
                .FirstOrDefaultAsync(cl => cl.CommentId == id && cl.UserId == user.Id);

            if (existingLike != null)
            {
                // Remove like
                _context.CommentLikes.Remove(existingLike);
                comment.LikeCount = Math.Max(0, comment.LikeCount - 1);
            }
            else
            {
                // Add like
                _context.CommentLikes.Add(new CommentLike
                {
                    CommentId = id,
                    UserId = user.Id
                });
                comment.LikeCount++;
            }

            await _context.SaveChangesAsync();

            return Json(new { success = true, likeCount = comment.LikeCount });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Pin(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }

            var comment = await _context.Comments
                .Include(c => c.Video)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (comment == null)
            {
                return NotFound();
            }

            // Only video owner can pin comments
            if (comment.Video.UserId != user.Id)
            {
                return Forbid();
            }

            comment.IsPinned = !comment.IsPinned;
            await _context.SaveChangesAsync();

            return Json(new { success = true, isPinned = comment.IsPinned });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Report(int id, string reason, string? description)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }

            var comment = await _context.Comments.FindAsync(id);
            if (comment == null)
            {
                return NotFound();
            }

            // Check if already reported by this user
            var existingReport = await _context.CommentReports
                .FirstOrDefaultAsync(cr => cr.CommentId == id && cr.ReporterId == user.Id);

            if (existingReport != null)
            {
                return Json(new { success = false, message = "You have already reported this comment." });
            }

            var report = new CommentReport
            {
                CommentId = id,
                ReporterId = user.Id,
                Reason = reason,
                Description = description,
                Status = ReportStatus.Pending,
                ReportedAt = DateTime.Now
            };

            _context.CommentReports.Add(report);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Comment reported successfully." });
        }
    }
}
