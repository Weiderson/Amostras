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
public class StatusController(IStatusRepository repository) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Add(StatusDTO dados)
    {
        var status = dados.ParaModelo();
        status.Id = 0;
        return (await repository.CreateAsync(status)).ParaHttp();
    }

    [HttpGet]
    public async Task<IActionResult> Get() =>
        Ok((await repository.GetAllAsync()).Select(StatusDTO.DoModelo));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetId(int id)
    {
        var status = await repository.GetIdAsync(id);
        return status is null ? NotFound("Registro inexistente.") : Ok(StatusDTO.DoModelo(status));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, StatusDTO dados)
    {
        if (dados.Id != id)
        {
            return BadRequest("O ID do registro deve ser igual ao da rota.");
        }

        if (dados.Versao is not { Length: 8 })
        {
            return BadRequest("Consulte o registro e envie a versão retornada antes de atualizar.");
        }

        var status = dados.ParaModelo();
        status.Versao = dados.Versao;
        return (await repository.UpdateAsync(status, dados.FinalizaAmostra)).ParaHttp();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id) =>
        (await repository.DeleteAsync(id)).ParaHttp();
}
