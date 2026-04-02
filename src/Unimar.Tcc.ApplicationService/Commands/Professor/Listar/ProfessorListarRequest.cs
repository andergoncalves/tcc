using NetDevPack.SimpleMediator;
using Unimar.Tcc.ApplicationService.DTOs;

namespace Unimar.Tcc.ApplicationService.Commands.Professor.Listar;

public class ProfessorListarRequest : IRequest<CommandResponse<List<ProfessorListarResponse>>>;
