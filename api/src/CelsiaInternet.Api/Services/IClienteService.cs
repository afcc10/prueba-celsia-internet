using CelsiaInternet.Api.Dtos;

namespace CelsiaInternet.Api.Services;

public interface IClienteService
{
    Task<List<ClienteDto>> GetAllAsync();
    Task<ClienteDto?> GetByIdAsync(string identificacion);
    Task<ClienteDetalleDto?> GetDetalleAsync(string identificacion);
    Task<ClienteDto> CreateAsync(ClienteCreateDto dto);
    Task<ClienteDto> UpdateAsync(string identificacion, ClienteUpdateDto dto);
    Task DeleteAsync(string identificacion);
}
