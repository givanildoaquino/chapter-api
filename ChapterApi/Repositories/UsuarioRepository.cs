using System.Threading.Tasks;
using ChapterApi.Contexts;
using ChapterApi.Interfaces;
using ChapterApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ChapterApi.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly ChapterContext _context;

        public UsuarioRepository(ChapterContext context)
        {
            _context = context;
        }

        public async Task<Usuario> LoginAsync(string email, string senha)
        {
            return await _context.Usuarios
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email == email && u.Senha == senha);
        }
    }
}
