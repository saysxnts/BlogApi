// O namespace deve corresponder à sua estrutura de pastas
namespace BlogApi.Models
{
    public class Comment
    {
        public int Id { get; set; }
        public string? Autor { get; set; }
        public string? Conteudo { get; set; }
        public int PostId { get; set; }
        public Post? Post { get; set; }
    }
}