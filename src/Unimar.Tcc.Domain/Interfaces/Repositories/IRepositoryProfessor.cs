using Unimar.Tcc.Domain.Entities;

namespace Unimar.Tcc.Domain.Interfaces.Repositories;

public interface IRepositoryProfessor
{
    Task<Professor?> GetByIdAsync(string id);
    Task<IList<Professor>> ListAsync();
    Task<IList<Professor>> ListByNomeAsync(string nome);
    Task<string> AddAsync(Professor Professor);
    Task UpdateAsync(string id, Professor Professor);
    Task DeleteAsync(string id);
    Task<IList<Professor>> ListWhereEqualsAsync(string nome);
    Task<IList<Professor>> ListWhereNotEqualsAsync(string nome);
    Task<IList<Professor>> ListWhereArrayContainsAsync(string nome01, string nome02);
    Task<IList<Professor>> ListWhereArrayContainsAnyAsync(string nome01, string nome02);
    Task<IList<Professor>> ListOrderAsync();
    Task<IList<Professor>> ListOrderDescAsync();
    Task<IList<Professor>> ListLimitAsync();
    Task<IList<Professor>> ListLimitAndOrderAsync();
}