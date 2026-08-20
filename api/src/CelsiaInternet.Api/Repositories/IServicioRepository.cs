using CelsiaInternet.Api.Entities;

namespace CelsiaInternet.Api.Repositories;

public interface IServicioRepository
{
    Task<List<Servicio>> GetByClienteAsync(string identificacion);
    Task<Servicio?> GetByIdAsync(string identificacion, string servicio);
    Task<bool> ExistsAsync(string identificacion, string servicio);
    Task AddAsync(Servicio servicio);
    void Update(Servicio servicio);
    void Remove(Servicio servicio);
    Task<int> SaveChangesAsync();
}
