using System.ComponentModel.DataAnnotations;

namespace ChapterApi.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(255)]
        public string Email { get; set; }

        [Required]
        [MaxLength(120)]
        public string Senha { get; set; }
    }
}
