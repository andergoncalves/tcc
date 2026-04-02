using NetDevPack.SimpleMediator;
using Unimar.Tcc.ApplicationService.Commands.Professor.Adicionar;
using Unimar.Tcc.ApplicationService.Commands.Professor.Atualizar;
using Unimar.Tcc.ApplicationService.Commands.Professor.Excluir;
using Unimar.Tcc.ApplicationService.Commands.Professor.Listar;
using Unimar.Tcc.ApplicationService.Commands.Professor.Obter;
using Unimar.Tcc.ApplicationService.DTOs;
using Unimar.Tcc.ApplicationService.Interfaces.Services;
using Unimar.Tcc.Infra.CrossCutting.ServiceNotification;

namespace Unimar.Tcc.ApplicationService.AppService;

public class AppServiceProfessor(
    IMediator mediator) : ServiceNotification, IAppServiceProfessor
{
    public async Task<CommandResponse<ProfessorObterResponse>> Obter(ProfessorObterRequest request)
    {
        var commandResponse = await mediator.Send(request);
        AddNotifications(commandResponse.Notificacoes);
        return commandResponse;
    }

    public Task<CommandResponse<ProfessorObterResponse>> ObterPorNome(ProfessorObterRequest request)
    {
        throw new NotImplementedException();
    }

    public async Task<CommandResponse<List<ProfessorListarResponse>>> Listar(ProfessorListarRequest request)
    {
        var commandResponse = await mediator.Send(request);
        AddNotifications(commandResponse.Notificacoes);
        return commandResponse;
    }

    public async Task<CommandResponse<ProfessorAdicionarResponse>> Adicionar(ProfessorAdicionarRequest request)
    {
        var commandResponse = await mediator.Send(request);
        AddNotifications(commandResponse.Notificacoes);

        return IsInvalid()
            ? new CommandResponse<ProfessorAdicionarResponse>(this)
            : commandResponse;
    }

    public async Task<CommandResponse<ProfessorAtualizarResponse>> Atualizar(ProfessorAtualizarRequest request)
    {
        var commandResponse = await mediator.Send(request);
        AddNotifications(commandResponse.Notificacoes);

        return IsInvalid()
            ? new CommandResponse<ProfessorAtualizarResponse>(this)
            : commandResponse;
    }

    public async Task<CommandResponse<ProfessorExcluirResponse>> Excluir(ProfessorExcluirRequest request)
    {
        var commandResponse = await mediator.Send(request);
        AddNotifications(commandResponse.Notificacoes);

        return IsInvalid()
            ? new CommandResponse<ProfessorExcluirResponse>(this)
            : commandResponse;
    }
}
