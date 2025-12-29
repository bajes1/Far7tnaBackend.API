using Far7tnaBackend.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace Far7tnaBackend.Api.Services
{
    public class NoOpNotificationSender : INotificationSender
    {
        private readonly ILogger<NoOpNotificationSender> _logger;

        public NoOpNotificationSender(ILogger<NoOpNotificationSender> logger)
        {
            _logger = logger;
        }

        public Task SendAsync(Guid userId, string title, string message, CancellationToken ct = default)
        {
            _logger.LogInformation("Notification (fake) sent to {UserId}: {Title} - {Message}",
                userId, title, message);

            // ما بنعمل إشي حقيقي الآن، بس هيك ما يكسر الشغل
            return Task.CompletedTask;
        }
    }
}
