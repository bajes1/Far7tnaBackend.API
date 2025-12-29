using Far7tnaBackend.Api.Hubs;
using Far7tnaBackend.Domain.Entities;
using Far7tnaBackend.Infrastructure.Persistence;
using Microsoft.AspNetCore.SignalR;
namespace Far7tnaBackend.Infrastructure.Services
{ 
    public interface INotificationSenderold {
        Task SendAsync(Guid userId,string title,string body); 
    } 
    public class NotificationSenderold : INotificationSenderold {
        private readonly AppDbContext _db; 
        private readonly IHubContext<NotificationsHub>
          _hub; public NotificationSenderold(AppDbContext db,IHubContext<NotificationsHub> hub){_db=db;_hub=hub;
        } 
        public async Task SendAsync(Guid userId,string title,string body){
            var n=new Notification{UserId=userId,Title=title,Body=body}; _db.Notifications.Add(n); await _db.SaveChangesAsync(); await _hub.Clients.User(userId.ToString()).SendAsync("notify", new{ n.Id,n.Title,n.Body,n.CreatedAt,n.IsRead }); } } }