using Mapster;
using NetDevPack.SimpleMediator;
using Unimar.Tcc.ApplicationService.DTOs;
using Unimar.Tcc.Domain.Interfaces.Repositories;
using Unimar.Tcc.Infra.CrossCutting.ServiceNotification;

namespace Unimar.Tcc.ApplicationService.Commands.Professor.Obter;

public class ProfessorObterHandler(
    IRepositoryProfessor repositoryProfessor) : ServiceNotification, IRequestHandler<ProfessorObterRequest, CommandResponse<ProfessorObterResponse>>
{
    public async Task<CommandResponse<ProfessorObterResponse>> Handle(ProfessorObterRequest request, CancellationToken cancellationToken)
    {
        var Professor = await repositoryProfessor.GetByIdAsync(request.Id);
        if (Professor is null)
        {
            AddNotification("ProfessorObterHandler", "Professor não encontrado.");
            return new CommandResponse<ProfessorObterResponse>(this);
        }

        return new CommandResponse<ProfessorObterResponse>(Professor.Adapt<ProfessorObterResponse>(), this);
    }
}
