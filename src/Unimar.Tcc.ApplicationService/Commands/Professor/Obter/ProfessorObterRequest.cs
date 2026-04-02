using NetDevPack.SimpleMediator;
using Unimar.Tcc.ApplicationService.DTOs;

namespace Unimar.Tcc.ApplicationService.Commands.Professor.Obter;

public class ProfessorObterRequest(string id) : IRequest<CommandResponse<ProfessorObterResponse>>
{
    public string Id { get; } = id;
}
