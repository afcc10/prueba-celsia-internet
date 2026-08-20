using CelsiaInternet.Api.Dtos;

namespace CelsiaInternet.Api.Services;

public interface IServicioService
{
    Task<List<ServicioDto>> GetByClienteAsync(string identificacion);
    Task<ServicioDto> CreateAsync(ServicioCreateDto dto);
    Task<ServicioDto> UpdateAsync(string identificacion, string servicio, ServicioUpdateDto dto);
    Task DeleteAsync(string identificacion, string servicio);
}
