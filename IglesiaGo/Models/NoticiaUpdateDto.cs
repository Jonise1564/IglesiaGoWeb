using System.ComponentModel.DataAnnotations;

namespace IglesiaGo.Models
{
    public class NoticiaUpdateDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El cuerpo de la noticia es obligatorio.")]
        public string Cuerpo { get; set; } = string.Empty;

        public DateTime? Fecha { get; set; }

        public string? ImagenPortada { get; set; }
    }
}