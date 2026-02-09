namespace SistemaEscolar.Site.Data;

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SistemaEscolar.Site.Data;

using Microsoft.AspNetCore.Identity;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{


    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Regiao>(entity => {
            entity.HasMany(r => r.SubRegioes)
                .WithOne(r => r.RegiaoPai)
                .HasForeignKey(r => r.RegiaoPaiId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasMany(r => r.Enderecos)
                .WithOne(r => r.Regiao)
                .HasForeignKey(r => r.RegiaoId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        // Defina o grupo de Usuário (Role) "Admin" no Identity
        builder.Entity<IdentityRole>().HasData(
            new IdentityRole
            {
                Id = "1",
                Name = "Admin",
                NormalizedName = "ADMIN"
            },
            new IdentityRole
            {
                Id = "2",
                Name = "Funcionário",
                NormalizedName = "FUNCIONÁRIO"
            }
        );

        // Defina as Permissões para o papel "Admin" (acesso total ao sistema)
        // Permissões podem ser implementadas via Claims, mas aqui apenas exemplificamos via comentários:
        // O papel "Admin" deve ter acesso total a todos os recursos do sistema.

        // Defina as Permissões para o papel "Funcionário" (acesso de leitura a alguns recursos do sistema)
        // O papel "Funcionário" deve ter acesso de leitura a recursos específicos, por exemplo:
        // - Visualizar dados de funcionários
        // - Visualizar relatórios
        // Para controle granular, implemente Claims ou políticas de autorização posteriormente.
    }

    public DbSet<SistemaEscolar.Site.Data.Linguagem> Linguagem { get; set; } = default!;
    public DbSet<SistemaEscolar.Site.Data.Regiao> Regiao { get; set; } = default!;
    public DbSet<SistemaEscolar.Site.Data.Endereco> Endereco { get; set; } = default!;
    public DbSet<SistemaEscolar.Site.Data.AtividadeDoNegocio> AtividadeDoNegocio { get; set; } = default!;
    public DbSet<SistemaEscolar.Site.Data.Empresa> Empresa { get; set; } = default!;
    public DbSet<SistemaEscolar.Site.Data.EmpresaAtividade> EmpresaAtividade { get; set; } = default!;

public DbSet<SistemaEscolar.Site.Data.AnoLetivo> AnoLetivo { get; set; } = default!;

public DbSet<SistemaEscolar.Site.Data.Segmento> Segmento { get; set; } = default!;

public DbSet<SistemaEscolar.Site.Data.Serie> Serie { get; set; } = default!;

public DbSet<SistemaEscolar.Site.Data.Turma> Turma { get; set; } = default!;

public DbSet<SistemaEscolar.Site.Data.Departamento> Departamento { get; set; } = default!;

public DbSet<SistemaEscolar.Site.Data.Cargo> Cargo { get; set; } = default!;

public DbSet<SistemaEscolar.Site.Data.CarteiraDeTrabalho> CarteiraDeTrabalho { get; set; } = default!;

public DbSet<SistemaEscolar.Site.Data.Funcionario> Funcionario { get; set; } = default!;

public DbSet<SistemaEscolar.Site.Data.FuncionarioDependente> FuncionarioDependente { get; set; } = default!;

public DbSet<SistemaEscolar.Site.Data.Salario> Salario { get; set; } = default!;

public DbSet<SistemaEscolar.Site.Data.SalarioDesconto> SalarioDesconto { get; set; } = default!;

public DbSet<SistemaEscolar.Site.Data.Gestor> Gestor { get; set; } = default!;
}
