using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LojaCarrosApi.Models
{
    [Table("carros")]
    public class Carro
    {
        [Key]
        [Required(ErrorMessage = "A placa é obrigatória")]
        public required string Placa { get; set; }

        [Required(ErrorMessage = "A marca é obrigatória")]
        public required string Marca { get; set; }

        [Required(ErrorMessage = "O modelo é obrigatório")]
        public required string Modelo { get; set; }

        [Range(1900, 3000)]
        public int Ano { get; set; }

        [Range(0, double.MaxValue)]
        public double Preco { get; set; }

        public string? Cor { get; set; }

        [Range(0, int.MaxValue)]
        public int Quilometragem { get; set; }
    }
}