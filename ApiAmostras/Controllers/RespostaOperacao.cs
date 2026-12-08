using Microsoft.AspNetCore.Mvc;
using static ApiAmostras.Services.ServicoResposta;

namespace ApiAmostras.Controllers;

internal static class RespostaOperacao
{
    internal static IActionResult ParaHttp(this RespostaGeral resultado) =>
        resultado switch
        {
            { Flag: true } => new OkObjectResult(resultado),
            { Erro: ErroOperacao.Inexistente } => new NotFoundObjectResult(resultado),
            { Erro: ErroOperacao.Conflito } => new ConflictObjectResult(resultado),
            _ => new BadRequestObjectResult(resultado)
        };
}
