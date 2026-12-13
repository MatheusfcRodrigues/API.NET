using Api.DTOs;
using Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/chamados")]
[Produces("application/json")]
public class ChamadosController(IChamadoService service) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<ChamadoResponse>(201)]
    public async Task<IActionResult> Criar(ChamadoRequest dados, CancellationToken ct)
    {
        var criado = await service.CriarAsync(dados, ct);
        return CreatedAtAction(nameof(Obter), new { id = criado.Id }, criado);
    }

    [HttpGet]
    public async Task<ActionResult<PaginaResponse>> Listar([FromQuery] FiltroChamados filtro, CancellationToken ct) =>
        await service.ListarAsync(filtro, ct);

    [HttpGet("resumo")]
    public async Task<ActionResult<ResumoResponse>> Resumo(CancellationToken ct) =>
        await service.ResumirAsync(ct);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ChamadoResponse>> Obter(int id, CancellationToken ct) =>
        await service.ObterAsync(id, ct) is { } c ? c : NotFound();

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ChamadoResponse>> Atualizar(int id, ChamadoRequest dados, CancellationToken ct) =>
        await service.AtualizarAsync(id, dados, ct) is { } c ? c : NotFound();

    [HttpPatch("{id:int}/status")]
    public async Task<ActionResult<ChamadoResponse>> AlterarStatus(int id, StatusRequest dados, CancellationToken ct) =>
        await service.AlterarStatusAsync(id, dados.Status!.Value, dados.Versao, ct) is { } c ? c : NotFound();

    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    public async Task<IActionResult> Excluir(int id, CancellationToken ct) =>
        await service.ExcluirAsync(id, ct) ? NoContent() : NotFound();
}
