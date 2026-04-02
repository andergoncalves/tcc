namespace Unimar.Tcc.ApplicationService.Commands.Professor.Excluir;

public class ProfessorExcluirResponse(string id, string mensagem)
{
    public string Id { get; } = id;
    public string Mensagem { get; } = mensagem;
}
