using Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Chamado> Chamados => Set<Chamado>();

    protected override void OnModelCreating(ModelBuilder b) =>
        b.Entity<Chamado>().Property(c => c.Versao).IsConcurrencyToken();

    public override Task<int> SaveChangesAsync(bool aceitar, CancellationToken ct = default)
    {
        foreach (var e in ChangeTracker.Entries<Chamado>()
                     .Where(e => e.State is EntityState.Added or EntityState.Modified))
        {
            e.Entity.TituloBusca = Texto.Normalizar(e.Entity.Titulo);
            e.Entity.SolicitanteBusca = Texto.Normalizar(e.Entity.Solicitante);
            e.Entity.Versao++;
        }
        return base.SaveChangesAsync(aceitar, ct);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder b) =>
        b.Properties<DateTime>().HaveConversion<UtcConverter>();
}

// O SQLite não guarda o fuso; marca as datas lidas como UTC.
public class UtcConverter() : ValueConverter<DateTime, DateTime>(
    v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
