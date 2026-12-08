using Amostras.Shared;
using ApiAmostras.Domain.Interfaces;
using ApiAmostras.Domain.Model;
using Microsoft.EntityFrameworkCore;
using static ApiAmostras.Services.ServicoResposta;

namespace ApiAmostras.Infrastructure.Repositories;

public class StatusRepository(ApplicationDbContext db) : IStatusRepository
{
    public Task<List<Status>> GetAllAsync() =>
        db.Status.AsNoTracking().OrderBy(s => s.Descricao).ToListAsync();

    public Task<Status?> GetIdAsync(int id) =>
        db.Status.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);

    public async Task<RespostaGeral> CreateAsync(Status status)
    {
        db.Status.Add(status);
        return await SalvarAsync("Registro inserido.");
    }

    public async Task<RespostaGeral> UpdateAsync(Status status, bool? finalizaAmostra)
    {
        var atual = await db.Status.FindAsync(status.Id);
        if (atual is null)
        {
            return StatusInexistente();
        }

        if (!atual.Versao.AsSpan().SequenceEqual(status.Versao))
        {
            return VersaoDesatualizada();
        }

        db.Entry(atual).Property(a => a.Versao).OriginalValue = status.Versao;
        atual.Descricao = status.Descricao;
        atual.FinalizaAmostra = finalizaAmostra ?? atual.FinalizaAmostra;
        return await SalvarAsync("Registro atualizado.");
    }

    public async Task<RespostaGeral> DeleteAsync(int id)
    {
        if (await db.Amostras.AnyAsync(a => a.StatusId == id))
        {
            return StatusEmUso();
        }

        try
        {
            var removidos = await db.Status.Where(s => s.Id == id).ExecuteDeleteAsync();
            return removidos == 0 ? StatusInexistente() : new(true, "Registro excluído.");
        }
        catch (Exception ex) when (SqlServerErrors.IsStatusReference(ex))
        {
            return StatusEmUso();
        }
    }

    private async Task<RespostaGeral> SalvarAsync(string mensagem)
    {
        try
        {
            await db.SaveChangesAsync();
            return new(true, mensagem);
        }
        catch (DbUpdateConcurrencyException)
        {
            return VersaoDesatualizada();
        }
        catch (DbUpdateException ex) when (SqlServerErrors.IsDuplicate(ex))
        {
            return new(false, "Já existe um status com a descrição informada.", ErroOperacao.Conflito);
        }
    }

    private static RespostaGeral VersaoDesatualizada() =>
        new(false, "O registro mudou. Consulte a versão atual antes de salvar.", ErroOperacao.Conflito);

    private static RespostaGeral StatusInexistente() =>
        new(false, "Status inexistente.", ErroOperacao.Inexistente);

    private static RespostaGeral StatusEmUso() =>
        new(false, "Mova as amostras vinculadas para outro status antes de excluir este registro.", ErroOperacao.Conflito);
}
