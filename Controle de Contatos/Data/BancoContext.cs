using Controle_de_Contatos.Data.Map;
using Controle_de_Contatos.Models;
using Microsoft.EntityFrameworkCore;

namespace Controle_de_Contatos.Data
{
    public class BancoContext : DbContext
    {
        // Construtor sem parâmetros para o design time
        public BancoContext(DbContextOptions<BancoContext> options)
            : base(options)
        {
        }

        public DbSet<ContatoModel> Contatos { get; set; }
        public DbSet<UsuarioModel> Usuarios { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new ContatoMap());

            base.OnModelCreating(modelBuilder);
        }
        // Opcional: configurar o banco se não encontrar as options
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Usa a mesma string do appsettings.json
                optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=Controle_de_ContatosDB;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }
    }
}