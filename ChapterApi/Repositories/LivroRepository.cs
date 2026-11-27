using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ChapterApi.Contexts;
using ChapterApi.Interfaces;
using ChapterApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ChapterApi.Repositories
{
    public class LivroRepository : ILivroRepository
    {
        private readonly ChapterContext _context;

        public LivroRepository(ChapterContext context)
        {
            _context = context;
        }

        public async Task<List<Livro>> ListarAsync()
        {
            return await _context.Livros.AsNoTracking().ToListAsync();
        }

        public async Task<Livro> BuscarPorIdAsync(int id)
        {
            return await _context.Livros.AsNoTracking().FirstOrDefaultAsync(l => l.Id == id);
        }

        public async Task<Livro> CadastrarAsync(Livro livro)
        {
            // O Id é gerado pelo banco (IDENTITY); ignora qualquer valor enviado pelo cliente.
            livro.Id = 0;

            _context.Livros.Add(livro);
            await _context.SaveChangesAsync();
            return livro;
        }

        public async Task<bool> AtualizarAsync(int id, Livro livro)
        {
            var livroBuscado = await _context.Livros.FindAsync(id);
            if (livroBuscado == null)
            {
                return false;
            }

            livroBuscado.Titulo = livro.Titulo;
            livroBuscado.QuantidadePaginas = livro.QuantidadePaginas;
            livroBuscado.Disponivel = livro.Disponivel;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeletarAsync(int id)
        {
            var livroBuscado = await _context.Livros.FindAsync(id);
            if (livroBuscado == null)
            {
                return false;
            }

            _context.Livros.Remove(livroBuscado);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
