using System.Collections.Generic;

// O namespace deve corresponder à sua estrutura de pastas.
// Se sua pasta é 'BlogApi/Models', o namespace deve ser 'BlogApi.Models'.
namespace BlogApi.Models
{
    public class Post
    {
        public int Id { get; set; }
        public string? Titulo { get; set; }
        public string? Conteudo { get; set; }
        public List<Comment> Comentarios { get; set; } = new List<Comment>();
    }
}