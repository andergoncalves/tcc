using Unimar.Tcc.ApplicationService.Commands.Professor.Adicionar;
using Unimar.Tcc.ApplicationService.Commands.Professor.Atualizar;
using Unimar.Tcc.ApplicationService.Commands.Professor.Excluir;
using Unimar.Tcc.ApplicationService.Commands.Professor.Listar;
using Unimar.Tcc.ApplicationService.Commands.Professor.Obter;
using Unimar.Tcc.ApplicationService.DTOs;
using Unimar.Tcc.Infra.CrossCutting.ServiceNotification.Interfaces;

namespace Unimar.Tcc.ApplicationService.Interfaces.Services
{
    public interface IAppServiceProfessor : IServiceNotification
    {
        Task<CommandResponse<ProfessorObterResponse>> Obter(ProfessorObterRequest request);
        Task<CommandResponse<ProfessorObterResponse>> ObterPorNome(ProfessorObterRequest request);
        Task<CommandResponse<List<ProfessorListarResponse>>> Listar(ProfessorListarRequest request);
        Task<CommandResponse<ProfessorAdicionarResponse>> Adicionar(ProfessorAdicionarRequest request);
        Task<CommandResponse<ProfessorAtualizarResponse>> Atualizar(ProfessorAtualizarRequest request);
        Task<CommandResponse<ProfessorExcluirResponse>> Excluir(ProfessorExcluirRequest request);
    }
}
