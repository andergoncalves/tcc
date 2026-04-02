using NetDevPack.SimpleMediator;
using Unimar.Tcc.ApplicationService.DTOs;

namespace Unimar.Tcc.ApplicationService.Commands.Professor.Atualizar;

public class ProfessorAtualizarRequest : IRequest<CommandResponse<ProfessorAtualizarResponse>>
{
    public string Id { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Disciplina { get; set; } = string.Empty;
}
