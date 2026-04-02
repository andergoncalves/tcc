using Mapster;
using NetDevPack.SimpleMediator;
using Unimar.Tcc.ApplicationService.DTOs;
using Unimar.Tcc.Domain.Interfaces.Repositories;
using Unimar.Tcc.Infra.CrossCutting.ServiceNotification;

namespace Unimar.Tcc.ApplicationService.Commands.Professor.Listar;

public class ProfessorListarHandler(
    IRepositoryProfessor repositoryProfessor) : ServiceNotification, IRequestHandler<ProfessorListarRequest, CommandResponse<List<ProfessorListarResponse>>>
{
    public async Task<CommandResponse<List<ProfessorListarResponse>>> Handle(ProfessorListarRequest request, CancellationToken cancellationToken)
    {
        var ProfessorsFb = await repositoryProfessor.ListAsync();
        return new CommandResponse<List<ProfessorListarResponse>>(ProfessorsFb.Adapt<List<ProfessorListarResponse>>(), this);
    }
}
