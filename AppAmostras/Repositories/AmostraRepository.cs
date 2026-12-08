using AppAmostras.Data;
using AppAmostras.Models;
using Microsoft.EntityFrameworkCore;

namespace AppAmostras.Repositories;

public class AmostraRepository(IDbContextFactory<ApplicationDbContext> factory) : IAmostraRepository
{
    public async Task<IEnumerable<Amostra>> GetAllAsync()
    {
        await using var db = await factory.CreateDbContextAsync();
        return await Listar(db.Amostras).ToListAsync();
    }

    public async Task<IEnumerable<Amostra>> GetFinalizadasRecentesAsync()
    {
        await using var db = await factory.CreateDbContextAsync();
        var ate = DateTime.Today.AddDays(1);
        var desde = ate.AddDays(-30);
        return await Listar(db.Amostras.Where(a =>
            a.DataRecebimento >= desde && a.DataRecebimento < ate && a.Status.FinalizaAmostra))
            .ToListAsync();
    }

    private static IQueryable<Amostra> Listar(IQueryable<Amostra> amostras) =>
        amostras.AsNoTracking().Include(a => a.Status).OrderBy(a => a.Codigo).ThenBy(a => a.DataRecebimento);

    public async Task<Amostra?> GetIdAsync(int id)
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.Amostras.AsNoTracking().Include(a => a.Status)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task CreateAsync(Amostra amostra)
    {
        await using var db = await factory.CreateDbContextAsync();
        db.Amostras.Add(amostra);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Amostra amostra)
    {
        await using var db = await factory.CreateDbContextAsync();
        var atual = await db.Amostras.FindAsync(amostra.Id)
            ?? throw new DbUpdateConcurrencyException();
        if (!atual.Versao.AsSpan().SequenceEqual(amostra.Versao))
        {
            throw new DbUpdateConcurrencyException();
        }

        db.Entry(atual).Property(a => a.Versao).OriginalValue = amostra.Versao;
        atual.Codigo = amostra.Codigo;
        atual.Descricao = amostra.Descricao;
        atual.DataRecebimento = amostra.DataRecebimento;
        atual.StatusId = amostra.StatusId;
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await using var db = await factory.CreateDbContextAsync();
        await db.Amostras.Where(a => a.Id == id).ExecuteDeleteAsync();
    }
}
