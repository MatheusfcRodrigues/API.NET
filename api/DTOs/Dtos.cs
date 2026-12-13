using System.ComponentModel.DataAnnotations;
using Api.Models;

namespace Api.DTOs;

public class ChamadoRequest
{
    [Required(ErrorMessage = "O título é obrigatório.")]
    [StringLength(100, MinimumLength = 5, ErrorMessage = "O título deve ter de 5 a 100 caracteres.")]
    public string Titulo { get; init => field = value?.Trim() ?? ""; } = "";

    [StringLength(1000, ErrorMessage = "A descrição deve ter até 1000 caracteres.")]
    public string? Descricao { get; init => field = value?.Trim(); }

    [Required(ErrorMessage = "O solicitante é obrigatório.")]
    [StringLength(80, MinimumLength = 3, ErrorMessage = "O solicitante deve ter de 3 a 80 caracteres.")]
    public string Solicitante { get; init => field = value?.Trim() ?? ""; } = "";

    [Required(ErrorMessage = "A prioridade é obrigatória.")]
    public Prioridade? Prioridade { get; init; }
    public int? Versao { get; init; }
}

public class StatusRequest
{
    [Required(ErrorMessage = "O status é obrigatório.")]
    public StatusChamado? Status { get; init; }
    public int? Versao { get; init; }
}

public class FiltroChamados
{
    public StatusChamado? Status { get; init; }
    public Prioridade? Prioridade { get; init; }
    public string? Busca { get; init; }
    public string? Ordenar { get; init; }
    public bool Desc { get; init; } = true;
    [Range(1, 1_000_000)] public int Pagina { get; init; } = 1;
    [Range(1, 100)] public int TamanhoPagina { get; init; } = 10;
}

public record ChamadoResponse(int Id, string Titulo, string? Descricao, string Solicitante,
    Prioridade Prioridade, StatusChamado Status, DateTime DataCriacao, DateTime DataAtualizacao, int Versao)
{
    public static ChamadoResponse De(Chamado c) => new(c.Id, c.Titulo, c.Descricao, c.Solicitante,
        c.Prioridade, c.Status, c.DataCriacao, c.DataAtualizacao, c.Versao);
}

public record PaginaResponse(IReadOnlyList<ChamadoResponse> Itens, int Total, int Pagina, int TamanhoPagina);
public record ResumoResponse(int Aberto, int EmAndamento, int Resolvido, int Fechado);
