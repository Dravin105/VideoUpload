using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VideoUpload.Data;
using VideoUpload.Models;

namespace VideoUpload.Controllers
{
    public class SearchController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SearchController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? query, string? category, string? sortBy, DateTime? dateFrom, DateTime? dateTo)
        {
            var videosQuery = _context.Videos
                .Where(v => v.Privacy == PrivacyStatus.Public)
                .Include(v => v.User)
                .AsQueryable();

            // Search by title
            if (!string.IsNullOrWhiteSpace(query))
            {
                videosQuery = videosQuery.Where(v => 
                    v.Title.Contains(query) || 
                    (v.Description != null && v.Description.Contains(query)) ||
                    (v.Tags != null && v.Tags.Contains(query)));
            }

            // Filter by category
            if (!string.IsNullOrWhiteSpace(category))
            {
                videosQuery = videosQuery.Where(v => v.Category == category);
            }

            // Filter by date
            if (dateFrom.HasValue)
            {
                videosQuery = videosQuery.Where(v => v.CreatedAt >= dateFrom.Value);
            }

            if (dateTo.HasValue)
            {
                videosQuery = videosQuery.Where(v => v.CreatedAt <= dateTo.Value);
            }

            // Sort
            videosQuery = sortBy?.ToLower() switch
            {
                "views" => videosQuery.OrderByDescending(v => v.ViewCount),
                "likes" => videosQuery.OrderByDescending(v => v.LikeCount),
                "date" => videosQuery.OrderByDescending(v => v.CreatedAt),
                _ => videosQuery.OrderByDescending(v => v.CreatedAt)
            };

            var videos = await videosQuery.ToListAsync();

            ViewBag.Query = query;
            ViewBag.Category = category;
            ViewBag.SortBy = sortBy;
            ViewBag.DateFrom = dateFrom;
            ViewBag.DateTo = dateTo;
            ViewBag.Categories = await _context.Videos
                .Where(v => v.Privacy == PrivacyStatus.Public)
                .Select(v => v.Category)
                .Distinct()
                .ToListAsync();

            return View(videos);
        }
    }
}
