using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppAmostras.Models
{
    [Table("Amostras")]
    public class Amostra
    {
        [Key]
        public int Id { get; set; }

        [Timestamp]
        public byte[] Versao { get; set; } = [];

        [MinLength(7, ErrorMessage = "O código da amostra deve ter 7 caracteres")]
        [MaxLength(450, ErrorMessage = "O código da amostra deve ter no máximo 450 caracteres")]
        [RegularExpression(@"^[A-Z0-9]+$", ErrorMessage = "O código da amostra deve conter apenas letras maiúsculas e números")]      
        public string Codigo { get; set; } = null!;

        [MinLength(10, ErrorMessage = "A descrição deve ter pelo menos 10 caracteres")]
        [MaxLength(150, ErrorMessage = "A descrição deve no máximo 150 caracteres")]
        public string Descricao { get; set; } = null!;

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:d}")]
        public DateTime DataRecebimento { get; set; } = DateTime.Now;

        [Range(1, int.MaxValue, ErrorMessage = "Selecione um status para a amostra.")]
        public int StatusId { get; set; }
        
        public Status Status { get; set; } = null!;

        [NotMapped]
        public string CodigoSalvo { get; set; }

    }
}
