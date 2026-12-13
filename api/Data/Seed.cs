using Api.Models;
using Microsoft.EntityFrameworkCore;
using static Api.Models.Prioridade;
using static Api.Models.StatusChamado;

namespace Api.Data;

public static class Seed
{
    public static async Task ExecutarAsync(AppDbContext db)
    {
        if (await db.Chamados.AnyAsync()) return;

        // 16 chamados antigos (ids 1025 a 1040)
        (string Titulo, StatusChamado Status)[] antigos =
        [
            ("Impressora do financeiro não imprime", Aberto), ("Solicitação de segundo monitor", Aberto),
            ("Wi-Fi instável na sala de reunião", Aberto), ("Teclado com teclas falhando", Aberto),
            ("Liberar acesso à pasta compartilhada", Aberto), ("Notebook não carrega a bateria", EmAndamento),
            ("Erro ao assinar documento digital", EmAndamento), ("Atualizar antivírus da recepção", Resolvido),
            ("Projetor do auditório sem imagem", Resolvido), ("Outlook não sincroniza o calendário", Resolvido),
            ("Instalar leitor de PDF", Resolvido), ("Mouse sem fio parou de funcionar", Resolvido),
            ("Ramal sem áudio", Resolvido), ("Configurar e-mail no celular", Fechado),
            ("Troca de toner da impressora", Fechado), ("Restaurar arquivo apagado", Fechado)
        ];
        string[] nomes = ["Carlos Nunes", "Fernanda Alves", "Lucas Moreira", "Beatriz Costa"];
        var inicio = new DateTime(2026, 11, 2, 12, 0, 0, DateTimeKind.Utc);

        for (var i = 0; i < antigos.Length; i++)
            Add(1025 + i, antigos[i].Titulo, nomes[i % nomes.Length], (Prioridade)(i % 3),
                antigos[i].Status, inicio.AddDays(i));

        // Primeira página, igual à imagem do desafio
        DateTime Dez(int dia, int hora = 12) => new(2026, 12, dia, hora, 0, 0, DateTimeKind.Utc);
        Add(1041, "Criar usuário para novo estagiário", "Camila Duarte", Baixa, Fechado, Dez(1));
        Add(1042, "Monitor sem sinal na recepção", "Diego Farias", Media, Resolvido, Dez(2));
        Add(1043, "Troca de senha do e-mail corporativo", "Aline Rocha", Baixa, Resolvido, Dez(3));
        Add(1044, "Lentidão no ERP no fim do dia", "Bruno Siqueira", Alta, EmAndamento, Dez(3, 15));
        Add(1045, "Acesso negado ao sistema de RH", "Patrícia Lima", Media, EmAndamento, Dez(4));
        Add(1046, "Servidor de arquivos fora do ar", "Marcos Andrade", Critica, EmAndamento, Dez(4, 15));
        Add(1047, "Instalar Visual Studio no notebook novo", "Juliana Prado", Baixa, Aberto, Dez(7));
        Add(1048, "VPN não conecta fora do escritório", "Rafael Teixeira", Alta, Aberto, Dez(7, 15));

        await db.SaveChangesAsync();

        void Add(int id, string titulo, string nome, Prioridade p, StatusChamado s, DateTime data) =>
            db.Chamados.Add(new Chamado
            {
                Id = id, Titulo = titulo, Solicitante = nome, Prioridade = p, Status = s,
                Descricao = p == Critica ? "Ninguém consegue acessar os arquivos da rede." : null,
                DataCriacao = data, DataAtualizacao = data
            });
    }
}
