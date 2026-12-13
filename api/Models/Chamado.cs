namespace Api.Models;

public enum Prioridade { Baixa, Media, Alta, Critica }
public enum StatusChamado { Aberto, EmAndamento, Resolvido, Fechado }

public class Chamado
{
    public int Id { get; set; }
    public required string Titulo { get; set; }
    public string? Descricao { get; set; }
    public required string Solicitante { get; set; }
    public Prioridade Prioridade { get; set; }
    public StatusChamado Status { get; set; } = StatusChamado.Aberto;
    public DateTime DataCriacao { get; set; }
    public DateTime DataAtualizacao { get; set; }
    public string TituloBusca { get; set; } = "";
    public string SolicitanteBusca { get; set; } = "";
    public int Versao { get; set; }
}
