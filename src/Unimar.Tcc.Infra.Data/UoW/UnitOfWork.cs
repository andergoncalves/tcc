using Unimar.Tcc.ApplicationService.Interfaces.UoW;
using Unimar.Tcc.Infra.CrossCutting.ServiceNotification;
using Unimar.Tcc.Infra.Data.Context;

namespace Unimar.Tcc.Infra.Data.UoW;

public class UnitOfWork(TccContext context) : ServiceNotification, IUnitOfWork
{
    public async Task<int> CommitAsync()
    {
        try
        {
            return await context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            AddNotification("Database", ex.InnerException == null ? ex.Message : $"{ex.Message} - {ex.InnerException.Message}");
            return 0;
        }
    }
}