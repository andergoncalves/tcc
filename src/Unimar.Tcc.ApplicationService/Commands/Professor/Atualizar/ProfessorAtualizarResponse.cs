namespace Unimar.Tcc.ApplicationService.Commands.Professor.Atualizar;

public class ProfessorAtualizarResponse(string id, string mensagem)
{
    public string Id { get; } = id;
    public string Mensagem { get; } = mensagem;
}
