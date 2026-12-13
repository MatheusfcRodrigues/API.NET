using Api.Data;
using Api.DTOs;
using Api.Errors;
using Api.Models;
using Api.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

public class ChamadoServiceTests : IDisposable
{
    private readonly SqliteConnection _conexao = new("Data Source=:memory:");
    private readonly ChamadoService _service;

    public ChamadoServiceTests()
    {
        _conexao.Open();
        var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_conexao).Options);
        db.Database.EnsureCreated();
        _service = new ChamadoService(db);
    }

    public void Dispose() => _conexao.Dispose();

    private Task<ChamadoResponse> Criar(Prioridade p = Prioridade.Baixa) => _service.CriarAsync(
        new ChamadoRequest { Titulo = "Impressão falhando", Solicitante = "Patrícia Lima", Prioridade = p }, default);

    private Task Mudar(int id, StatusChamado s) => _service.AlterarStatusAsync(id, s, null, default);

    [Fact]
    public async Task Chamado_nasce_aberto() => Assert.Equal(StatusChamado.Aberto, (await Criar()).Status);

    [Fact]
    public async Task Nao_pula_de_aberto_para_fechado()
    {
        var c = await Criar();
        await Assert.ThrowsAsync<RegraNegocioException>(() => Mudar(c.Id, StatusChamado.Fechado));
    }

    [Fact]
    public async Task Resolvido_reabre_e_nao_pode_ser_excluido()
    {
        var c = await Criar();
        await Mudar(c.Id, StatusChamado.EmAndamento);
        await Mudar(c.Id, StatusChamado.Resolvido);
        await Mudar(c.Id, StatusChamado.EmAndamento);
        await Assert.ThrowsAsync<RegraNegocioException>(() => _service.ExcluirAsync(c.Id, default));
    }

    [Fact]
    public async Task Fechado_nao_muda()
    {
        var c = await Criar();
        await Mudar(c.Id, StatusChamado.EmAndamento);
        await Mudar(c.Id, StatusChamado.Resolvido);
        await Mudar(c.Id, StatusChamado.Fechado);
        await Assert.ThrowsAsync<RegraNegocioException>(() => Mudar(c.Id, StatusChamado.EmAndamento));
    }

    [Fact]
    public async Task Critica_exige_descricao()
    {
        var erro = await Assert.ThrowsAsync<RegraNegocioException>(() => Criar(Prioridade.Critica));
        Assert.Equal(422, erro.Status);
    }

    [Fact]
    public async Task Busca_ignora_acentos()
    {
        await Criar();
        Assert.Equal(1, (await _service.ListarAsync(new FiltroChamados { Busca = "patricia" }, default)).Total);
    }
}
