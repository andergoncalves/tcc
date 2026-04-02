using Unimar.Tcc.Infra.CrossCutting.NotificationPattern;
using Unimar.Tcc.Infra.CrossCutting.NotificationPattern.DTOs;
using Unimar.Tcc.Infra.CrossCutting.ServiceNotification.Interfaces;

namespace Unimar.Tcc.Infra.CrossCutting.ServiceNotification;

public class ServiceNotification : Notifiable, IServiceNotification
{
    public bool IsServiceValid  => IsValid();
    public bool IsServiceInvalid => IsInvalid();
    public IReadOnlyCollection<Notification> ServiceNotifications => Notifications;
}