using System.Collections.Generic;
using System.Threading.Tasks;
using ChapterApi.Models;

namespace ChapterApi.Interfaces
{
    public interface ILivroRepository
    {
        Task<List<Livro>> ListarAsync();
        Task<Livro> BuscarPorIdAsync(int id);
        Task<Livro> CadastrarAsync(Livro livro);
        Task<bool> AtualizarAsync(int id, Livro livro);
        Task<bool> DeletarAsync(int id);
    }
}
