using CelsiaInternet.Api.Data;
using CelsiaInternet.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace CelsiaInternet.Api.Repositories;

public class ServicioRepository : IServicioRepository
{
    private readonly CelsiaDbContext _context;

    public ServicioRepository(CelsiaDbContext context)
    {
        _context = context;
    }

    public async Task<List<Servicio>> GetByClienteAsync(string identificacion)
    {
        return await _context.Servicios
            .AsNoTracking()
            .Where(s => s.Identificacion == identificacion)
            .OrderBy(s => s.NombreServicio)
            .ToListAsync();
    }

    public async Task<Servicio?> GetByIdAsync(string identificacion, string servicio)
    {
        return await _context.Servicios
            .FirstOrDefaultAsync(s => s.Identificacion == identificacion && s.NombreServicio == servicio);
    }

    public async Task<bool> ExistsAsync(string identificacion, string servicio)
    {
        return await _context.Servicios
            .AnyAsync(s => s.Identificacion == identificacion && s.NombreServicio == servicio);
    }

    public async Task AddAsync(Servicio servicio)
    {
        await _context.Servicios.AddAsync(servicio);
    }

    public void Update(Servicio servicio)
    {
        _context.Servicios.Update(servicio);
    }

    public void Remove(Servicio servicio)
    {
        _context.Servicios.Remove(servicio);
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}
