using NetDevPack.SimpleMediator;
using Unimar.Tcc.ApplicationService.DTOs;

namespace Unimar.Tcc.ApplicationService.Commands.Professor.Excluir;

public class ProfessorExcluirRequest(string id) : IRequest<CommandResponse<ProfessorExcluirResponse>>
{
    public string Id { get; } = id;
}
