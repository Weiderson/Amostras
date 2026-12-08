using ApiAmostras.Application.DTOs;
using ApiAmostras.Domain.Interfaces;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiAmostras.Controllers.v1;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
[Authorize]
public class AmostraController(IAmostraRepository repository) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Add(AmostraDTO dados)
    {
        var amostra = dados.ParaModelo();
        amostra.Id = 0;
        return (await repository.CreateAsync(amostra)).ParaHttp();
    }

    [HttpGet]
    public async Task<IActionResult> Get() =>
        Ok((await repository.GetAllAsync()).Select(AmostraDTO.DoModelo));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetId(int id)
    {
        var amostra = await repository.GetIdAsync(id);
        return amostra is null ? NotFound("Registro inexistente.") : Ok(AmostraDTO.DoModelo(amostra));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, AmostraDTO dados)
    {
        if (dados.Id != id)
        {
            return BadRequest("O ID do registro deve ser igual ao da rota.");
        }

        if (dados.Versao is not { Length: 8 })
        {
            return BadRequest("Consulte o registro e envie a versão retornada antes de atualizar.");
        }

        var amostra = dados.ParaModelo();
        amostra.Versao = dados.Versao;
        return (await repository.UpdateAsync(amostra)).ParaHttp();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id) =>
        (await repository.DeleteAsync(id)).ParaHttp();
}
