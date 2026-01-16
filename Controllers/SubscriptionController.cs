using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VideoUpload.Data;
using VideoUpload.Models;

namespace VideoUpload.Controllers
{
    [Authorize]
    public class SubscriptionController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public SubscriptionController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpPost]
        public async Task<IActionResult> Subscribe(string channelId, bool notificationsEnabled = true)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }

            if (user.Id == channelId)
            {
                return BadRequest("You cannot subscribe to your own channel.");
            }

            var channel = await _userManager.FindByIdAsync(channelId);
            if (channel == null)
            {
                return NotFound();
            }

            var existingSubscription = await _context.Subscriptions
                .FirstOrDefaultAsync(s => s.SubscriberId == user.Id && s.ChannelId == channelId);

            if (existingSubscription != null)
            {
                return Json(new { success = false, message = "Already subscribed." });
            }

            var subscription = new Subscription
            {
                SubscriberId = user.Id,
                ChannelId = channelId,
                NotificationsEnabled = notificationsEnabled,
                SubscribedAt = DateTime.Now
            };

            _context.Subscriptions.Add(subscription);
            await _context.SaveChangesAsync();

            var subscriberCount = await _context.Subscriptions
                .CountAsync(s => s.ChannelId == channelId);

            return Json(new { success = true, subscriberCount });
        }

        [HttpPost]
        public async Task<IActionResult> Unsubscribe(string channelId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }

            var subscription = await _context.Subscriptions
                .FirstOrDefaultAsync(s => s.SubscriberId == user.Id && s.ChannelId == channelId);

            if (subscription == null)
            {
                return Json(new { success = false, message = "Not subscribed." });
            }

            _context.Subscriptions.Remove(subscription);
            await _context.SaveChangesAsync();

            var subscriberCount = await _context.Subscriptions
                .CountAsync(s => s.ChannelId == channelId);

            return Json(new { success = true, subscriberCount });
        }

        [HttpPost]
        public async Task<IActionResult> ToggleNotifications(string channelId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }

            var subscription = await _context.Subscriptions
                .FirstOrDefaultAsync(s => s.SubscriberId == user.Id && s.ChannelId == channelId);

            if (subscription == null)
            {
                return NotFound();
            }

            subscription.NotificationsEnabled = !subscription.NotificationsEnabled;
            await _context.SaveChangesAsync();

            return Json(new { success = true, notificationsEnabled = subscription.NotificationsEnabled });
        }

        [HttpGet]
        public async Task<IActionResult> GetSubscriberCount(string channelId)
        {
            var count = await _context.Subscriptions
                .CountAsync(s => s.ChannelId == channelId);

            return Json(new { subscriberCount = count });
        }
    }
}
