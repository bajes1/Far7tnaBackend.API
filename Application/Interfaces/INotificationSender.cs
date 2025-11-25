using System;
using System.Threading.Tasks;
namespace Far7tnaBackend.Api.Application.Interfaces
{
    public interface INotificationSender
    {
        Task SendAsync(Guid userId, string title, string body);
    }
}
