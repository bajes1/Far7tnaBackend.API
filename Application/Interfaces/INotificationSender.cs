
using System;
using System.Threading.Tasks;
using Far7tnaBackend.Application.Interfaces;
using Far7tnaBackend.Application.DTOs;
namespace Far7tnaBackend.Application.Interfaces
{
    public interface INotificationSender
    {
        Task SendAsync(Guid userId, string title, string message, CancellationToken ct = default);
    }
}

