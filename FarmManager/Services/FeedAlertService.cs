//using FarmManager.Data;
//using FarmManager.Models;
//using FarmManager.Utility;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Identity.UI.Services;
//using Microsoft.EntityFrameworkCore;

//namespace FarmManager.Services
//{
//    public class FeedAlertService : IFeedAlertService
//    {
//        private readonly ApplicationDbContext _context;
//        private readonly IEmailSender _emailSender;
//        private readonly UserManager<IdentityUser> _userManager;

//        public FeedAlertService(ApplicationDbContext context, IEmailSender emailSender, UserManager<IdentityUser> userManager)
//        {
//            _context = context;
//            _emailSender = emailSender;
//            _userManager = userManager;
//        }

//        public async Task CheckFeedLevelsAndAlert()
//        {
//            var lowFeeds = await _context.Feeds
//                .Where(f => f.QuantityAvailable <= f.AlertThreshold)
//                .ToListAsync();

//            foreach (var feed in lowFeeds)
//            {
//                await SendLowFeedAlert(feed);
//            }
//        }

//        private async Task SendLowFeedAlert(Feed feed)
//        {
//            var allUsers = await _userManager.Users.ToListAsync();
//            var farmManagers = new List<IdentityUser>();

//            foreach (var user in allUsers)
//            {
//                if (await _userManager.IsInRoleAsync(user, SD.Role_FarmManager))
//                {
//                    farmManagers.Add(user);
//                }
//            }

//            foreach (var manager in farmManagers)
//            {
//                await _emailSender.SendEmailAsync(
//                    manager.Email,
//                    "Low Feed Alert",
//                    $"The quantity of {feed.Name} is below the alert threshold. Current quantity: {feed.QuantityAvailable} {feed.Unit}"
//                );
//            }
//        }
//    }

//    public interface IFeedAlertService
//    {
//        Task CheckFeedLevelsAndAlert();
//    }
//}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FarmManager.Data;
using FarmManager.Models;
using FarmManager.Utility;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FarmManager.Services
{
    public class FeedAlertService : IFeedAlertService
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailSender _emailSender;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ILogger<FeedAlertService> _logger;

        public FeedAlertService(
            ApplicationDbContext context,
            IEmailSender emailSender,
            UserManager<IdentityUser> userManager,
            ILogger<FeedAlertService> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _emailSender = emailSender ?? throw new ArgumentNullException(nameof(emailSender));
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task CheckFeedLevelsAndAlert()
        {
            try
            {
                var lowFeeds = await _context.Feeds
                    .Where(f => f.QuantityAvailable <= f.AlertThreshold)
                    .ToListAsync();

                if (lowFeeds.Any())
                {
                    var farmManagers = await GetFarmManagersAsync();
                    foreach (var feed in lowFeeds)
                    {
                        await SendLowFeedAlert(feed, farmManagers);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while checking feed levels and sending alerts.");
            }
        }

        private async Task<List<IdentityUser>> GetFarmManagersAsync()
        {
            return (List<IdentityUser>)await _userManager.GetUsersInRoleAsync(SD.Role_FarmManager);
        }

        private async Task SendLowFeedAlert(Feed feed, IEnumerable<IdentityUser> farmManagers)
        {
            var subject = "Low Feed Alert";
            var message = $"The quantity of {feed.Name} is below the alert threshold. Current quantity: {feed.QuantityAvailable} {feed.Unit}";

            foreach (var manager in farmManagers)
            {
                try
                {
                    await _emailSender.SendEmailAsync(manager.Email, subject, message);
                    _logger.LogInformation($"Low feed alert sent to {manager.Email} for feed: {feed.Name}");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Failed to send low feed alert to {manager.Email} for feed: {feed.Name}");
                }
            }
        }
    }

    public interface IFeedAlertService
    {
        Task CheckFeedLevelsAndAlert();
    }
}