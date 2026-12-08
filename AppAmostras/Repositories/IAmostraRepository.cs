using AppAmostras.Models;

namespace AppAmostras.Repositories
{
    public interface IAmostraRepository
    {
        Task<IEnumerable<Amostra>> GetAllAsync();
        Task<IEnumerable<Amostra>> GetFinalizadasRecentesAsync();
        Task<Amostra?> GetIdAsync(int id);    
        Task CreateAsync(Amostra amostra);
        Task UpdateAsync(Amostra amostra);
        Task DeleteAsync(int id);
    }
}
