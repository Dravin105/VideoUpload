using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using VideoUpload.Data;
using VideoUpload.Models;

namespace VideoUpload.Controllers
{
    public class VideoController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _environment;
        private readonly IConfiguration _configuration;
        private readonly ILogger<VideoController> _logger;

        public VideoController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IWebHostEnvironment environment,
            IConfiguration configuration,
            ILogger<VideoController> logger)
        {
            _context = context;
            _userManager = userManager;
            _environment = environment;
            _configuration = configuration;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Watch(int id)
        {
            var video = await _context.Videos
                .Include(v => v.User)
                .Include(v => v.Comments)
                    .ThenInclude(c => c.User)
                .Include(v => v.Comments)
                    .ThenInclude(c => c.Replies)
                        .ThenInclude(r => r.User)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (video == null)
            {
                return NotFound();
            }

            // Check privacy
            var currentUser = await _userManager.GetUserAsync(User);
            if (video.Privacy == PrivacyStatus.Private && 
                (currentUser == null || currentUser.Id != video.UserId))
            {
                return Forbid();
            }

            // Track view
            await TrackView(video.Id, currentUser?.Id);

            // Get user's like/dislike status
            VideoLike? userLike = null;
            if (currentUser != null)
            {
                userLike = await _context.VideoLikes
                    .FirstOrDefaultAsync(vl => vl.VideoId == id && vl.UserId == currentUser.Id);
            }

            ViewBag.UserLike = userLike;
            ViewBag.IsSubscribed = currentUser != null && await _context.Subscriptions
                .AnyAsync(s => s.SubscriberId == currentUser.Id && s.ChannelId == video.UserId);

            return View(video);
        }

        [Authorize]
        [HttpGet]
        public IActionResult Upload()
        {
            return View();
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upload(VideoUploadViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }

            try
            {
                // Handle video file upload
                string videoFileName = string.Empty;
                if (model.VideoFile != null && model.VideoFile.Length > 0)
                {
                    var allowedExtensions = _configuration.GetSection("FileUpload:AllowedVideoExtensions").Get<string[]>();
                    var maxSize = _configuration.GetValue<long>("FileUpload:MaxVideoSize");
                    var uploadPath = _configuration.GetValue<string>("FileUpload:VideoUploadPath") ?? "wwwroot/uploads/videos";

                    var extension = Path.GetExtension(model.VideoFile.FileName).ToLowerInvariant();
                    if (allowedExtensions == null || !allowedExtensions.Contains(extension))
                    {
                        ModelState.AddModelError("VideoFile", "Invalid video file format.");
                        return View(model);
                    }

                    if (model.VideoFile.Length > maxSize)
                    {
                        ModelState.AddModelError("VideoFile", $"Video file size exceeds maximum allowed size ({maxSize / 1024 / 1024} MB).");
                        return View(model);
                    }

                    var uploadDir = Path.Combine(_environment.WebRootPath, uploadPath);
                    if (!Directory.Exists(uploadDir))
                    {
                        Directory.CreateDirectory(uploadDir);
                    }

                    videoFileName = $"{Guid.NewGuid()}{extension}";
                    var videoFilePath = Path.Combine(uploadDir, videoFileName);
                    using (var stream = new FileStream(videoFilePath, FileMode.Create))
                    {
                        await model.VideoFile.CopyToAsync(stream);
                    }
                }

                // Handle thumbnail upload
                string? thumbnailFileName = null;
                if (model.ThumbnailFile != null && model.ThumbnailFile.Length > 0)
                {
                    var allowedExtensions = _configuration.GetSection("FileUpload:AllowedThumbnailExtensions").Get<string[]>();
                    var maxSize = _configuration.GetValue<long>("FileUpload:MaxThumbnailSize");
                    var uploadPath = _configuration.GetValue<string>("FileUpload:ThumbnailUploadPath") ?? "wwwroot/uploads/thumbnails";

                    var extension = Path.GetExtension(model.ThumbnailFile.FileName).ToLowerInvariant();
                    if (allowedExtensions != null && allowedExtensions.Contains(extension) && model.ThumbnailFile.Length <= maxSize)
                    {
                        var uploadDir = Path.Combine(_environment.WebRootPath, uploadPath);
                        if (!Directory.Exists(uploadDir))
                        {
                            Directory.CreateDirectory(uploadDir);
                        }

                        thumbnailFileName = $"{Guid.NewGuid()}{extension}";
                        var thumbnailFilePath = Path.Combine(uploadDir, thumbnailFileName);
                        using (var stream = new FileStream(thumbnailFilePath, FileMode.Create))
                        {
                            await model.ThumbnailFile.CopyToAsync(stream);
                        }
                    }
                }

                var video = new Video
                {
                    Title = model.Title,
                    Description = model.Description,
                    VideoPath = $"/uploads/videos/{videoFileName}",
                    ThumbnailPath = thumbnailFileName != null ? $"/uploads/thumbnails/{thumbnailFileName}" : null,
                    Category = model.Category,
                    Tags = model.Tags,
                    Privacy = model.Privacy,
                    UserId = user.Id,
                    CreatedAt = DateTime.Now
                };

                _context.Videos.Add(video);
                await _context.SaveChangesAsync();

                return RedirectToAction("Watch", new { id = video.Id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading video");
                ModelState.AddModelError("", "An error occurred while uploading the video. Please try again.");
                return View(model);
            }
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Like(int videoId, bool isLike)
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

            var existingLike = await _context.VideoLikes
                .FirstOrDefaultAsync(vl => vl.VideoId == videoId && vl.UserId == user.Id);

            if (existingLike != null)
            {
                if (existingLike.IsLike == isLike)
                {
                    // Remove like/dislike
                    _context.VideoLikes.Remove(existingLike);
                    if (isLike)
                        video.LikeCount = Math.Max(0, video.LikeCount - 1);
                    else
                        video.DislikeCount = Math.Max(0, video.DislikeCount - 1);
                }
                else
                {
                    // Toggle from like to dislike or vice versa
                    existingLike.IsLike = isLike;
                    if (isLike)
                    {
                        video.LikeCount++;
                        video.DislikeCount = Math.Max(0, video.DislikeCount - 1);
                    }
                    else
                    {
                        video.DislikeCount++;
                        video.LikeCount = Math.Max(0, video.LikeCount - 1);
                    }
                }
            }
            else
            {
                // New like/dislike
                _context.VideoLikes.Add(new VideoLike
                {
                    VideoId = videoId,
                    UserId = user.Id,
                    IsLike = isLike
                });

                if (isLike)
                    video.LikeCount++;
                else
                    video.DislikeCount++;
            }

            await _context.SaveChangesAsync();

            return Json(new { 
                likeCount = video.LikeCount, 
                dislikeCount = video.DislikeCount,
                userLike = existingLike?.IsLike 
            });
        }

        private async Task TrackView(int videoId, string? userId)
        {
            // Generate anonymous user ID if not authenticated
            var anonymousUserId = userId ?? Request.Cookies["AnonymousUserId"] ?? Guid.NewGuid().ToString();
            if (userId == null)
            {
                Response.Cookies.Append("AnonymousUserId", anonymousUserId, new CookieOptions
                {
                    Expires = DateTimeOffset.Now.AddYears(1)
                });
            }

            // Check if view already exists (prevent duplicate views)
            var existingView = await _context.VideoViews
                .FirstOrDefaultAsync(vv => vv.VideoId == videoId && 
                    vv.UserId == anonymousUserId &&
                    vv.ViewedAt > DateTime.Now.AddHours(-1)); // Count one view per hour per user

            if (existingView == null)
            {
                _context.VideoViews.Add(new VideoView
                {
                    VideoId = videoId,
                    UserId = anonymousUserId,
                    IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString(),
                    UserAgent = Request.Headers["User-Agent"].ToString(),
                    ViewedAt = DateTime.Now
                });

                var video = await _context.Videos.FindAsync(videoId);
                if (video != null)
                {
                    video.ViewCount++;
                    await _context.SaveChangesAsync();
                }
            }
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }

            var video = await _context.Videos.FindAsync(id);
            if (video == null || video.UserId != user.Id)
            {
                return Forbid();
            }

            var model = new VideoEditViewModel
            {
                Id = video.Id,
                Title = video.Title,
                Description = video.Description,
                Category = video.Category,
                Tags = video.Tags,
                Privacy = video.Privacy
            };

            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(VideoEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }

            var video = await _context.Videos.FindAsync(model.Id);
            if (video == null || video.UserId != user.Id)
            {
                return Forbid();
            }

            video.Title = model.Title;
            video.Description = model.Description;
            video.Category = model.Category;
            video.Tags = model.Tags;
            video.Privacy = model.Privacy;
            video.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return RedirectToAction("Watch", new { id = video.Id });
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }

            var video = await _context.Videos.FindAsync(id);
            if (video == null || video.UserId != user.Id)
            {
                return Forbid();
            }

            _context.Videos.Remove(video);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "Home");
        }
    }

    public class VideoUploadViewModel
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(5000)]
        public string? Description { get; set; }

        [Required]
        [Display(Name = "Video File")]
        public IFormFile VideoFile { get; set; } = null!;

        [Display(Name = "Thumbnail Image")]
        public IFormFile? ThumbnailFile { get; set; }

        [Required]
        [StringLength(50)]
        public string Category { get; set; } = "General";

        [Display(Name = "Tags (comma-separated)")]
        public string? Tags { get; set; }

        [Required]
        [Display(Name = "Privacy")]
        public PrivacyStatus Privacy { get; set; } = PrivacyStatus.Public;
    }

    public class VideoEditViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(5000)]
        public string? Description { get; set; }

        [Required]
        [StringLength(50)]
        public string Category { get; set; } = "General";

        [Display(Name = "Tags (comma-separated)")]
        public string? Tags { get; set; }

        [Required]
        [Display(Name = "Privacy")]
        public PrivacyStatus Privacy { get; set; } = PrivacyStatus.Public;
    }
}
