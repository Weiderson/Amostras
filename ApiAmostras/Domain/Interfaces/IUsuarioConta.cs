using ApiAmostras.Application.DTOs;
using ApiAmostras.Domain.Model;
using static ApiAmostras.Services.ServicoResposta;

namespace ApiAmostras.Domain.Interfaces;

public interface IUsuarioContaRepository
{
    Task<(RespostaGeral Resposta, string? LinkDesenvolvimento)> CreateAccount(
        Usuario usuario, Func<string, string, string> gerarLink);
    Task<(RespostaGeral Resposta, string? LinkDesenvolvimento)> ReenviarConfirmacaoAsync(
        LoginDTO dados, Func<string, string, string> gerarLink);
    Task<bool> ConfirmarEmailAsync(string userId, string code);
    Task<RespostaLogin> LoginAccount(LoginDTO loginDTO);
}
