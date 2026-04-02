using Mapster;
using NetDevPack.SimpleMediator;
using Unimar.Tcc.ApplicationService.DTOs;
using Unimar.Tcc.Domain.Interfaces.Repositories;
using Unimar.Tcc.Infra.CrossCutting.ServiceNotification;

namespace Unimar.Tcc.ApplicationService.Commands.Professor.Adicionar;

public class ProfessorAdicionarHandler(
    IRepositoryProfessor repositoryProfessor) : ServiceNotification, IRequestHandler<ProfessorAdicionarRequest, CommandResponse<ProfessorAdicionarResponse>>
{
    public async Task<CommandResponse<ProfessorAdicionarResponse>> Handle(ProfessorAdicionarRequest request, CancellationToken cancellationToken)
    {
        var Professor = request.Adapt<Domain.Entities.Professor>();

        var id = await repositoryProfessor.AddAsync(Professor);

        return new CommandResponse<ProfessorAdicionarResponse>(new ProfessorAdicionarResponse(id, "Professor adicionado com sucesso!"), this);
    }
}
