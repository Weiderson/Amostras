using ApiAmostras.Application.DTOs;
using ApiAmostras.Domain.Interfaces;
using ApiAmostras.Domain.Model;
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using static ApiAmostras.Services.ServicoResposta;

namespace ApiAmostras.Controllers.v1;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
public class UsuarioContaController(IUsuarioContaRepository repository) : ControllerBase
{
    [HttpPost("registrar")]
    public async Task<IActionResult> Registrar(UsuarioDTO dados)
    {
        var usuario = new Usuario
        {
            Id = dados.Id,
            Name = dados.Name,
            Email = dados.Email,
            Password = dados.Password,
            ConfirmPassword = dados.ConfirmPassword
        };
        var (resposta, link) = await repository.CreateAccount(usuario, GerarLink);
        return RespostaDeConfirmacao(resposta, link);
    }

    [HttpPost("reenviar-confirmacao")]
    public async Task<IActionResult> ReenviarConfirmacao(LoginDTO dados)
    {
        var (resposta, link) = await repository.ReenviarConfirmacaoAsync(dados, GerarLink);
        return RespostaDeConfirmacao(resposta, link);
    }

    private string GerarLink(string userId, string code) =>
        Url.ActionLink(nameof(ConfirmarEmail), values: new { version = "1", userId, code })
        ?? throw new InvalidOperationException("Não foi possível gerar o link de confirmação.");

    private IActionResult RespostaDeConfirmacao(RespostaGeral resposta, string? link) =>
        link is null
            ? resposta.ParaHttp()
            : Ok(new { resposta.Flag, resposta.Message, LinkConfirmacao = link });

    [HttpGet("confirmar-email")]
    public async Task<IActionResult> ConfirmarEmail([FromQuery] string userId, [FromQuery] string code) =>
        await repository.ConfirmarEmailAsync(userId, code)
            ? Ok("E-mail confirmado.")
            : BadRequest("Link de confirmação inválido ou expirado.");

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDTO dados)
    {
        var resultado = await repository.LoginAccount(dados);
        return resultado.Flag ? Ok(resultado) : Unauthorized(resultado);
    }
}
