using NetDevPack.SimpleMediator;
using Unimar.Tcc.ApplicationService.DTOs;
using Unimar.Tcc.Domain.Interfaces.Repositories;
using Unimar.Tcc.Infra.CrossCutting.ServiceNotification;

namespace Unimar.Tcc.ApplicationService.Commands.Professor.Excluir;

public class ProfessorExcluirHandler(
    IRepositoryProfessor repositoryProfessor) : ServiceNotification, IRequestHandler<ProfessorExcluirRequest, CommandResponse<ProfessorExcluirResponse>>
{
    public async Task<CommandResponse<ProfessorExcluirResponse>> Handle(ProfessorExcluirRequest request,
        CancellationToken cancellationToken)
    {
        var Professor = await repositoryProfessor.GetByIdAsync(request.Id);
        if (Professor is null)
        {
            AddNotification("ProfessorExcluirHandler", "Professor não encontrado.");
            return new CommandResponse<ProfessorExcluirResponse>(this);
        }

        await repositoryProfessor.DeleteAsync(Professor.Id);

        return new CommandResponse<ProfessorExcluirResponse>(new ProfessorExcluirResponse(Professor.Id, "Professor excluído com sucesso!"), this);
    }
}
