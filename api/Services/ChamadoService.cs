using System.Linq.Expressions;
using Api.Data;
using Api.DTOs;
using Api.Errors;
using Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Api.Services;

public interface IChamadoService
{
    Task<PaginaResponse> ListarAsync(FiltroChamados filtro, CancellationToken ct);
    Task<ResumoResponse> ResumirAsync(CancellationToken ct);
    Task<ChamadoResponse?> ObterAsync(int id, CancellationToken ct);
    Task<ChamadoResponse> CriarAsync(ChamadoRequest dados, CancellationToken ct);
    Task<ChamadoResponse?> AtualizarAsync(int id, ChamadoRequest dados, CancellationToken ct);
    Task<ChamadoResponse?> AlterarStatusAsync(int id, StatusChamado novo, int? versao, CancellationToken ct);
    Task<bool> ExcluirAsync(int id, CancellationToken ct);
}

public class ChamadoService(AppDbContext db) : IChamadoService
{
    private static readonly Dictionary<StatusChamado, StatusChamado[]> Transicoes = new()
    {
        [StatusChamado.Aberto] = [StatusChamado.EmAndamento],
        [StatusChamado.EmAndamento] = [StatusChamado.Resolvido],
        [StatusChamado.Resolvido] = [StatusChamado.Fechado, StatusChamado.EmAndamento],
        [StatusChamado.Fechado] = []
    };

    public async Task<PaginaResponse> ListarAsync(FiltroChamados f, CancellationToken ct)
    {
        var query = db.Chamados.AsNoTracking();
        if (f.Status is not null) query = query.Where(c => c.Status == f.Status);
        if (f.Prioridade is not null) query = query.Where(c => c.Prioridade == f.Prioridade);
        if (!string.IsNullOrWhiteSpace(f.Busca))
        {
            var termo = Texto.Normalizar(f.Busca.Trim());
            query = query.Where(c => c.TituloBusca.Contains(termo) || c.SolicitanteBusca.Contains(termo));
        }

        IOrderedQueryable<Chamado> Por<T>(Expression<Func<Chamado, T>> chave) =>
            f.Desc ? query.OrderByDescending(chave) : query.OrderBy(chave);
        var ordenada = f.Ordenar?.ToLowerInvariant() switch
        {
            "id" => Por(c => c.Id),
            "titulo" => Por(c => c.TituloBusca),
            "solicitante" => Por(c => c.SolicitanteBusca),
            "prioridade" => Por(c => c.Prioridade),
            "status" => Por(c => c.Status),
            _ => Por(c => c.DataCriacao)
        };

        var total = await query.CountAsync(ct);
        var itens = await ordenada
            .ThenByDescending(c => c.Id)
            .Skip((f.Pagina - 1) * f.TamanhoPagina).Take(f.TamanhoPagina)
            .ToListAsync(ct);

        return new(itens.Select(ChamadoResponse.De).ToList(), total, f.Pagina, f.TamanhoPagina);
    }

    public async Task<ResumoResponse> ResumirAsync(CancellationToken ct)
    {
        var totais = await db.Chamados.GroupBy(c => c.Status)
            .Select(g => new { g.Key, Qtd = g.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Qtd, ct);
        int Qtd(StatusChamado s) => totais.GetValueOrDefault(s);
        return new(Qtd(StatusChamado.Aberto), Qtd(StatusChamado.EmAndamento),
                   Qtd(StatusChamado.Resolvido), Qtd(StatusChamado.Fechado));
    }

    public async Task<ChamadoResponse?> ObterAsync(int id, CancellationToken ct) =>
        await db.Chamados.FindAsync([id], ct) is { } c ? ChamadoResponse.De(c) : null;

    public async Task<ChamadoResponse> CriarAsync(ChamadoRequest d, CancellationToken ct)
    {
        ValidarCritica(d);
        var agora = DateTime.UtcNow;
        var chamado = new Chamado
        {
            Titulo = d.Titulo, Descricao = d.Descricao, Solicitante = d.Solicitante,
            Prioridade = d.Prioridade!.Value, DataCriacao = agora, DataAtualizacao = agora
        };
        db.Chamados.Add(chamado);
        await db.SaveChangesAsync(ct);
        return ChamadoResponse.De(chamado);
    }

    public async Task<ChamadoResponse?> AtualizarAsync(int id, ChamadoRequest d, CancellationToken ct)
    {
        var chamado = await db.Chamados.FindAsync([id], ct);
        if (chamado is null) return null;
        GarantirNaoFechado(chamado);
        ConferirVersao(chamado, d.Versao);
        ValidarCritica(d);

        chamado.Titulo = d.Titulo;
        chamado.Descricao = d.Descricao;
        chamado.Solicitante = d.Solicitante;
        chamado.Prioridade = d.Prioridade!.Value;
        return await SalvarAlteracaoAsync(chamado, ct);
    }

    public async Task<ChamadoResponse?> AlterarStatusAsync(int id, StatusChamado novo, int? versao, CancellationToken ct)
    {
        var chamado = await db.Chamados.FindAsync([id], ct);
        if (chamado is null) return null;
        GarantirNaoFechado(chamado);
        ConferirVersao(chamado, versao);
        if (!Transicoes[chamado.Status].Contains(novo))
            throw new RegraNegocioException($"Não é permitido mudar o status de {chamado.Status} para {novo}.");

        chamado.Status = novo;
        return await SalvarAlteracaoAsync(chamado, ct);
    }

    public async Task<bool> ExcluirAsync(int id, CancellationToken ct)
    {
        var chamado = await db.Chamados.FindAsync([id], ct);
        if (chamado is null) return false;
        if (chamado.Status != StatusChamado.Aberto)
            throw new RegraNegocioException("Só é possível excluir chamados com status Aberto.");

        db.Chamados.Remove(chamado);
        await db.SaveChangesAsync(ct);
        return true;
    }

    private async Task<ChamadoResponse> SalvarAlteracaoAsync(Chamado chamado, CancellationToken ct)
    {
        chamado.DataAtualizacao = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        return ChamadoResponse.De(chamado);
    }

    private static void GarantirNaoFechado(Chamado c)
    {
        if (c.Status == StatusChamado.Fechado)
            throw new RegraNegocioException("Um chamado Fechado não pode ser alterado.");
    }

    private static void ConferirVersao(Chamado c, int? versao)
    {
        if (versao is not null && versao != c.Versao)
            throw new RegraNegocioException("O chamado foi alterado por outra pessoa. Recarregue e tente de novo.");
    }

    private static void ValidarCritica(ChamadoRequest d)
    {
        if (d.Prioridade == Prioridade.Critica && (d.Descricao?.Length ?? 0) < 20)
            throw new RegraNegocioException(
                "Chamados críticos exigem descrição com no mínimo 20 caracteres.",
                StatusCodes.Status422UnprocessableEntity);
    }
}
