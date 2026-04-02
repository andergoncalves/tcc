using Unimar.Tcc.Domain.Entities.Base;

namespace Unimar.Tcc.Domain.Entities;

public class Professor : EntityBase<string>
{
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Disciplina { get; set; } = string.Empty;
    public bool Ativo { get; set; } = true;
    public DateTime DataCadastro { get; set; }
}
