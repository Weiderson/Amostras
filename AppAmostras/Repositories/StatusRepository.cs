using Amostras.Shared;
using AppAmostras.Data;
using AppAmostras.Models;
using Microsoft.EntityFrameworkCore;

namespace AppAmostras.Repositories;

public class StatusRepository(IDbContextFactory<ApplicationDbContext> factory) : IStatusRepository
{
    public async Task<IEnumerable<Status>> GetAllAsync()
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.Status.AsNoTracking().OrderBy(s => s.Descricao).ToListAsync();
    }

    public async Task<Status?> GetIdAsync(int id)
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.Status.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task CreateAsync(Status status)
    {
        await using var db = await factory.CreateDbContextAsync();
        db.Status.Add(status);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Status status)
    {
        await using var db = await factory.CreateDbContextAsync();
        var atual = await db.Status.FindAsync(status.Id)
            ?? throw new DbUpdateConcurrencyException();
        if (!atual.Versao.AsSpan().SequenceEqual(status.Versao))
        {
            throw new DbUpdateConcurrencyException();
        }

        db.Entry(atual).Property(a => a.Versao).OriginalValue = status.Versao;
        atual.Descricao = status.Descricao;
        atual.FinalizaAmostra = status.FinalizaAmostra;
        await db.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await using var db = await factory.CreateDbContextAsync();
        if (await db.Amostras.AnyAsync(a => a.StatusId == id))
        {
            return false;
        }

        try
        {
            await db.Status.Where(s => s.Id == id).ExecuteDeleteAsync();
            return true;
        }
        catch (Exception ex) when (SqlServerErrors.IsStatusReference(ex))
        {
            return false;
        }
    }
}
