using Mapster;
using NetDevPack.SimpleMediator;
using Unimar.Tcc.ApplicationService.DTOs;
using Unimar.Tcc.Domain.Interfaces.Repositories;
using Unimar.Tcc.Infra.CrossCutting.ServiceNotification;

namespace Unimar.Tcc.ApplicationService.Commands.Professor.Atualizar;

public class ProfessorAtualizarHandler(
    IRepositoryProfessor repositoryProfessor) : ServiceNotification, IRequestHandler<ProfessorAtualizarRequest, CommandResponse<ProfessorAtualizarResponse>>
{
    public async Task<CommandResponse<ProfessorAtualizarResponse>> Handle(ProfessorAtualizarRequest request, CancellationToken cancellationToken)
    {
        var Professor = await repositoryProfessor.GetByIdAsync(request.Id.ToString());
        if (Professor is null)
        {
            AddNotification("ProfessorAtualizarHandler", "Professor não encontrado.");
            return new CommandResponse<ProfessorAtualizarResponse>(this);
        }

        request.Adapt(Professor);

        await repositoryProfessor.UpdateAsync(Professor.Id, Professor);

        return new CommandResponse<ProfessorAtualizarResponse>(new ProfessorAtualizarResponse(Professor.Id, "Professor atualizado com sucesso!"), this);
    }
}
