using Unimar.Tcc.Infra.CrossCutting.ServiceNotification.Interfaces;

namespace Unimar.Tcc.ApplicationService.Interfaces.UoW;

public interface IUnitOfWork : IServiceNotification
{
    Task<int> CommitAsync();
}