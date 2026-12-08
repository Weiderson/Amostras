using Amostras.Shared;
using ApiAmostras.Domain.Interfaces;
using ApiAmostras.Domain.Model;
using Microsoft.EntityFrameworkCore;
using static ApiAmostras.Services.ServicoResposta;

namespace ApiAmostras.Infrastructure.Repositories;

public class AmostraRepository(ApplicationDbContext db) : IAmostraRepository
{
    public async Task<IEnumerable<Amostra>> GetAllAsync() =>
        await db.Amostras.AsNoTracking().ToListAsync();

    public Task<Amostra?> GetIdAsync(int id) =>
        db.Amostras.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);

    public async Task<RespostaGeral> CreateAsync(Amostra amostra)
    {
        db.Amostras.Add(amostra);
        return await SalvarAsync("Registro inserido.");
    }

    public async Task<RespostaGeral> UpdateAsync(Amostra amostra)
    {
        var atual = await db.Amostras.FindAsync(amostra.Id);
        if (atual is null)
        {
            return AmostraInexistente();
        }

        if (!atual.Versao.AsSpan().SequenceEqual(amostra.Versao))
        {
            return VersaoDesatualizada();
        }

        db.Entry(atual).Property(a => a.Versao).OriginalValue = amostra.Versao;
        atual.Codigo = amostra.Codigo;
        atual.Descricao = amostra.Descricao;
        atual.DataRecebimento = amostra.DataRecebimento;
        atual.StatusId = amostra.StatusId;
        return await SalvarAsync("Registro atualizado.");
    }

    public async Task<RespostaGeral> DeleteAsync(int id)
    {
        var removidos = await db.Amostras.Where(a => a.Id == id).ExecuteDeleteAsync();
        return removidos == 0 ? AmostraInexistente() : new(true, "Registro excluído.");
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
            return new(false, "Já existe uma amostra com o código informado.", ErroOperacao.Conflito);
        }
        catch (DbUpdateException ex) when (SqlServerErrors.IsStatusReference(ex))
        {
            return new(false, "O status informado não existe.", ErroOperacao.Invalido);
        }
    }

    private static RespostaGeral VersaoDesatualizada() =>
        new(false, "O registro mudou. Consulte a versão atual antes de salvar.", ErroOperacao.Conflito);

    private static RespostaGeral AmostraInexistente() =>
        new(false, "Amostra inexistente.", ErroOperacao.Inexistente);
}
