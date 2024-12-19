 global using Microsoft.AspNetCore.SignalR;

namespace ServeEase_v3.SignalRHub
{
    public class NotificationHub:Hub
    {
        private readonly NotificationService _notificationService;

        public NotificationHub(NotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        public override async Task OnConnectedAsync()
        {
            var userId = Context.UserIdentifier; // Ensure SignalR is set up to use the user's ID
            if (userId != null)
            {
                var unreadNotifications = await _notificationService.GetUnreadNotificationsAsync(userId);

                foreach (var notification in unreadNotifications)
                {
                    await Clients.Caller.SendAsync("ReceiveNotification", notification.Message);
                }

                var notificationIds = unreadNotifications.Select(n => n.Id).ToList();
                await _notificationService.MarkNotificationsAsReadAsync(notificationIds);
            }

            await base.OnConnectedAsync();
        }
    }
}
