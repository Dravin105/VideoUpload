using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VideoUpload.Data;
using VideoUpload.Models;

namespace VideoUpload.Controllers
{
    [Authorize]
    public class PlaylistController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public PlaylistController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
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

            var playlists = await _context.Playlists
                .Where(p => p.UserId == user.Id)
                .Include(p => p.PlaylistVideos)
                    .ThenInclude(pv => pv.Video)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return View(playlists);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PlaylistViewModel model)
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

            var playlist = new Playlist
            {
                Name = model.Name,
                Description = model.Description,
                IsPublic = model.IsPublic,
                UserId = user.Id,
                CreatedAt = DateTime.Now
            };

            _context.Playlists.Add(playlist);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", new { id = playlist.Id });
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }

            var playlist = await _context.Playlists
                .Include(p => p.User)
                .Include(p => p.PlaylistVideos)
                    .ThenInclude(pv => pv.Video)
                        .ThenInclude(v => v.User)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (playlist == null)
            {
                return NotFound();
            }

            // Check if user can view (owner or public)
            if (playlist.UserId != user.Id && !playlist.IsPublic)
            {
                return Forbid();
            }

            return View(playlist);
        }

        [HttpPost]
        public async Task<IActionResult> AddVideo(int playlistId, int videoId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }

            var playlist = await _context.Playlists.FindAsync(playlistId);
            if (playlist == null || playlist.UserId != user.Id)
            {
                return Forbid();
            }

            var video = await _context.Videos.FindAsync(videoId);
            if (video == null)
            {
                return NotFound();
            }

            // Check if video already in playlist
            var existing = await _context.PlaylistVideos
                .FirstOrDefaultAsync(pv => pv.PlaylistId == playlistId && pv.VideoId == videoId);

            if (existing != null)
            {
                return Json(new { success = false, message = "Video already in playlist." });
            }

            var maxPosition = await _context.PlaylistVideos
                .Where(pv => pv.PlaylistId == playlistId)
                .MaxAsync(pv => (int?)pv.Position) ?? -1;

            var playlistVideo = new PlaylistVideo
            {
                PlaylistId = playlistId,
                VideoId = videoId,
                Position = maxPosition + 1,
                AddedAt = DateTime.Now
            };

            _context.PlaylistVideos.Add(playlistVideo);
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> RemoveVideo(int playlistId, int videoId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }

            var playlist = await _context.Playlists.FindAsync(playlistId);
            if (playlist == null || playlist.UserId != user.Id)
            {
                return Forbid();
            }

            var playlistVideo = await _context.PlaylistVideos
                .FirstOrDefaultAsync(pv => pv.PlaylistId == playlistId && pv.VideoId == videoId);

            if (playlistVideo == null)
            {
                return NotFound();
            }

            _context.PlaylistVideos.Remove(playlistVideo);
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

            var playlist = await _context.Playlists.FindAsync(id);
            if (playlist == null || playlist.UserId != user.Id)
            {
                return Forbid();
            }

            _context.Playlists.Remove(playlist);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }

    public class PlaylistViewModel
    {
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        [Display(Name = "Public Playlist")]
        public bool IsPublic { get; set; } = true;
    }
}
