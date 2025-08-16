using Microsoft.EntityFrameworkCore;
using BlogApi.Models; // Importa nossas classes de modelo

// O namespace deve corresponder à sua estrutura de pastas
namespace BlogApi.Data
{
    public class BlogContext : DbContext
    {
        public DbSet<Post> Posts { get; set; }
        public DbSet<Comment> Comments { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Define que usaremos o SQLite e especifica o nome do arquivo do banco
            optionsBuilder.UseSqlite("Data Source=blog.db");
        }
    }
}