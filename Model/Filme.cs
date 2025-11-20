using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RazorPagesFilmes.Model
{
    public class Filme
    {
        [Key]
        [Column(TypeName = "integer")]
        public int Id { get; set; }
        [Display(Name = "Título")]
        [Column(TypeName = "varchar(100)")]
        public string Titulo { get; set; } = string.Empty;
        [Display(Name = "Data Lançamento")]
        [DataType(DataType.Date)]
        public DateOnly DataLancamento { get; set; }
        [Display(Name = "Gênero")]
        [Column(TypeName = "varchar(50)")]
        public string Genero { get; set; } = string.Empty;
        [Display(Name = "Preço")]
        [Column(TypeName = "numeric(10,2)")]
        public decimal Preco {  get; set; } = decimal.Zero;
        [Display(Name = "Avaliação")]
        [Column(TypeName = "integer")]
        public int Avaliacao { get; set; } = 0;
    }
}
