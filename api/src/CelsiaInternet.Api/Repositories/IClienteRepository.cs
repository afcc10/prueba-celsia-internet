using CelsiaInternet.Api.Entities;

namespace CelsiaInternet.Api.Repositories;

public interface IClienteRepository
{
    Task<List<Cliente>> GetAllAsync();
    Task<Cliente?> GetByIdAsync(string identificacion);
    Task<Cliente?> GetByIdWithServiciosAsync(string identificacion);
    Task<bool> ExistsAsync(string identificacion);
    Task AddAsync(Cliente cliente);
    void Update(Cliente cliente);
    void Remove(Cliente cliente);
    Task<int> SaveChangesAsync();
}
