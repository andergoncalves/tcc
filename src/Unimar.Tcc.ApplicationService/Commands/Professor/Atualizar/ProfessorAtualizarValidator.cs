using FluentValidation;

namespace Unimar.Tcc.ApplicationService.Commands.Professor.Atualizar;

public class ProfessorAtualizarValidator : AbstractValidator<ProfessorAtualizarRequest>
{
    public ProfessorAtualizarValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("O Id do Professor é obrigatório.");

        RuleFor(x => x.Nome)
            .NotNull().WithMessage("O nome do Professor é obrigatório.")
            .NotEmpty().WithMessage("O nome do Professor é obrigatório.")
            .MaximumLength(100).WithMessage("O nome do Professor deve ter no máximo 100 caracteres.");

        RuleFor(x => x.Email)
            .NotNull().WithMessage("O e-mail é obrigatório.")
            .NotEmpty().WithMessage("O e-mail é obrigatório.")
            .EmailAddress().WithMessage("O e-mail informado é inválido.")
            .MaximumLength(150).WithMessage("O e-mail deve ter no máximo 150 caracteres.");

        RuleFor(x => x.Disciplina)
            .NotNull().WithMessage("A disciplina é obrigatória.")
            .NotEmpty().WithMessage("A disciplina é obrigatória.")
            .MaximumLength(50).WithMessage("A disciplina deve ter no máximo 50 caracteres.");
    }
}
