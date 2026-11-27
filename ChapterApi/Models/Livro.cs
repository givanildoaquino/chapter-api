using System.ComponentModel.DataAnnotations;

namespace ChapterApi.Models
{
    public class Livro
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O título do livro é obrigatório.")]
        [MaxLength(150, ErrorMessage = "O título deve ter no máximo 150 caracteres.")]
        public string Titulo { get; set; }

        public int? QuantidadePaginas { get; set; }

        public bool? Disponivel { get; set; }
    }
}
