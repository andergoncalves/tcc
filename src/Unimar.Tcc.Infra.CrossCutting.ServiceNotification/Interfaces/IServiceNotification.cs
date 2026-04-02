using Unimar.Tcc.Infra.CrossCutting.NotificationPattern.DTOs;

namespace Unimar.Tcc.Infra.CrossCutting.ServiceNotification.Interfaces;

public interface IServiceNotification
{
    bool IsServiceValid { get; }
    bool IsServiceInvalid { get; }
    IReadOnlyCollection<Notification> ServiceNotifications { get; }
}