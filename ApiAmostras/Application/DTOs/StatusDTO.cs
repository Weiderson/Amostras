using System.ComponentModel.DataAnnotations;
using ApiAmostras.Domain.Model;

namespace ApiAmostras.Application.DTOs
{
    public class StatusDTO   
    {        
        public int Id { get; set; }

        [MinLength(5, ErrorMessage = "A descrição deve ter pelo menos 5 caracteres")]
        [MaxLength(50, ErrorMessage = "O descrição deve no máximo 50 caracteres")]
        public string Descricao { get; set; } = null!;

        public bool? FinalizaAmostra { get; set; }

        public byte[]? Versao { get; set; }

        internal Status ParaModelo() => new()
        {
            Id = Id,
            Descricao = Descricao,
            FinalizaAmostra = FinalizaAmostra ?? false
        };

        internal static StatusDTO DoModelo(Status status) => new()
        {
            Id = status.Id,
            Descricao = status.Descricao,
            FinalizaAmostra = status.FinalizaAmostra,
            Versao = status.Versao
        };
    }
}
