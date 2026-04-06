using Microsoft.EntityFrameworkCore;
using TarefasApi.Models;

namespace TarefasApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Essa linha é a que transforma a sua classe Tarefa em uma tabela no SQL Server
        public DbSet<Tarefa> Tarefas { get; set; }
    }
}