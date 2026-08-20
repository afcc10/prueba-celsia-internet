using CelsiaInternet.Api.Data;
using CelsiaInternet.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace CelsiaInternet.Api.Repositories;

public class ClienteRepository : IClienteRepository
{
    private readonly CelsiaDbContext _context;

    public ClienteRepository(CelsiaDbContext context)
    {
        _context = context;
    }

    public async Task<List<Cliente>> GetAllAsync()
    {
        return await _context.Clientes.AsNoTracking().OrderBy(c => c.Identificacion).ToListAsync();
    }

    public async Task<Cliente?> GetByIdAsync(string identificacion)
    {
        return await _context.Clientes.FirstOrDefaultAsync(c => c.Identificacion == identificacion);
    }

    public async Task<Cliente?> GetByIdWithServiciosAsync(string identificacion)
    {
        return await _context.Clientes
            .Include(c => c.Servicios)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Identificacion == identificacion);
    }

    public async Task<bool> ExistsAsync(string identificacion)
    {
        return await _context.Clientes.AnyAsync(c => c.Identificacion == identificacion);
    }

    public async Task AddAsync(Cliente cliente)
    {
        await _context.Clientes.AddAsync(cliente);
    }

    public void Update(Cliente cliente)
    {
        _context.Clientes.Update(cliente);
    }

    public void Remove(Cliente cliente)
    {
        _context.Clientes.Remove(cliente);
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}
