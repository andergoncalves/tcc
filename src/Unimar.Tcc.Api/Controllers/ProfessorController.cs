using Microsoft.AspNetCore.Mvc;
using Unimar.Tcc.Api.Controllers.Base;
using Unimar.Tcc.ApplicationService.Commands.Professor.Adicionar;
using Unimar.Tcc.ApplicationService.Commands.Professor.Atualizar;
using Unimar.Tcc.ApplicationService.Commands.Professor.Excluir;
using Unimar.Tcc.ApplicationService.Commands.Professor.Listar;
using Unimar.Tcc.ApplicationService.Commands.Professor.Obter;
using Unimar.Tcc.ApplicationService.DTOs;
using Unimar.Tcc.ApplicationService.Interfaces.Services;

namespace Unimar.Tcc.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProfessorController(IAppServiceProfessor appServiceProfessor) : UnimarControllerBase
{
    [HttpGet("obter")]
    [ProducesResponseType(typeof(CommandResponse<ProfessorObterResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Obter([FromQuery] string id)
    {
        var commandResponse = await appServiceProfessor.Obter(new ProfessorObterRequest(id));
        return RespostaCustomizada(commandResponse);
    }

    [HttpGet("listar")]
    [ProducesResponseType(typeof(CommandResponse<IEnumerable<ProfessorListarResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar()
    {
        var commandResponse = await appServiceProfessor.Listar(new ProfessorListarRequest());
        return RespostaCustomizada(commandResponse);
    }

    [HttpPost("adicionar")]
    [ProducesResponseType(typeof(CommandResponse<ProfessorAdicionarResponse>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Adicionar(ProfessorAdicionarRequest request)
    {
        var commandResponse = await appServiceProfessor.Adicionar(request);
        return RespostaCustomizada(commandResponse);
    }

    [HttpPut("atualizar")]
    [ProducesResponseType(typeof(CommandResponse<ProfessorAtualizarResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Atualizar(ProfessorAtualizarRequest request)
    {
        var commandResponse = await appServiceProfessor.Atualizar(request);
        return RespostaCustomizada(commandResponse);
    }

    [HttpDelete("excluir")]
    [ProducesResponseType(typeof(CommandResponse<ProfessorExcluirResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Excluir([FromQuery] string id)
    {
        var commandResponse = await appServiceProfessor.Excluir(new ProfessorExcluirRequest(id));
        return RespostaCustomizada(commandResponse);
    }
}
