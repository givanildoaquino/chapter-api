using System.Threading.Tasks;
using ChapterApi.Models;

namespace ChapterApi.Interfaces
{
    public interface IUsuarioRepository
    {
        Task<Usuario> LoginAsync(string email, string senha);
    }
}
