using NetDevPack.SimpleMediator;
using Unimar.Tcc.ApplicationService.DTOs;

namespace Unimar.Tcc.ApplicationService.Commands.Professor.Adicionar;

public class ProfessorAdicionarRequest : IRequest<CommandResponse<ProfessorAdicionarResponse>>
{
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Disciplina { get; set; } = string.Empty;
}
