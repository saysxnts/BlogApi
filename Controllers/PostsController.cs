using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using BlogApi.Data;   // Importa nosso DbContext
using BlogApi.Models; // Importa nossos Models

namespace BlogApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // Define a rota base como /api/Posts
    public class PostsController : ControllerBase
    {
        private readonly BlogContext _context;

        // O BlogContext é injetado aqui pelo sistema de Injeção de Dependência do ASP.NET Core
        public PostsController(BlogContext context)
        {
            _context = context;
        }

        // GET: api/Posts
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Post>>> GetPosts()
        {
            // Inclui os comentários relacionados a cada post na resposta
            return await _context.Posts.Include(p => p.Comentarios).ToListAsync();
        }

        // GET: api/Posts/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Post>> GetPost(int id)
        {
            var post = await _context.Posts.Include(p => p.Comentarios).FirstOrDefaultAsync(p => p.Id == id);

            if (post == null)
            {
                return NotFound(); // Retorna 404 se o post não for encontrado
            }

            return post;
        }


        // POST: api/Posts
        [HttpPost]
        public async Task<ActionResult<Post>> CreatePost(Post post)
        {
            _context.Posts.Add(post);
            await _context.SaveChangesAsync(); // Salva as mudanças no banco de dados

            // Retorna um status 201 Created com o link para o novo post e o objeto criado
            return CreatedAtAction(nameof(GetPost), new { id = post.Id }, post);
        }
    }
}