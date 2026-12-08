using System.ComponentModel.DataAnnotations;
namespace ApiAmostras.Application.DTOs
{
    public class LoginDTO
    {
        [Required]
        [EmailAddress]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; } = string.Empty;
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [StringLength(16, ErrorMessage = "O código do autenticador é inválido.")]
        public string? CodigoAutenticador { get; set; }
    }
}
