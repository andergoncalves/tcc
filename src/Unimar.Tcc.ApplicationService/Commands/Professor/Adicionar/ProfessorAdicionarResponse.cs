namespace Unimar.Tcc.ApplicationService.Commands.Professor.Adicionar;

public class ProfessorAdicionarResponse(string id, string mensagem)
{
    public string Id { get; } = id;
    public string Mensagem { get; } = mensagem;
}
