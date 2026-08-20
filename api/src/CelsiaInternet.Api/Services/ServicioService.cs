using CelsiaInternet.Api.Common;
using CelsiaInternet.Api.Dtos;
using CelsiaInternet.Api.Entities;
using CelsiaInternet.Api.Repositories;

namespace CelsiaInternet.Api.Services;

public class ServicioService : IServicioService
{
    private readonly IServicioRepository _servicioRepository;
    private readonly IClienteRepository _clienteRepository;

    public ServicioService(IServicioRepository servicioRepository, IClienteRepository clienteRepository)
    {
        _servicioRepository = servicioRepository;
        _clienteRepository = clienteRepository;
    }

    public async Task<List<ServicioDto>> GetByClienteAsync(string identificacion)
    {
        if (!await _clienteRepository.ExistsAsync(identificacion))
        {
            throw new RecursoNoEncontradoException($"El cliente {identificacion} no existe");
        }

        var servicios = await _servicioRepository.GetByClienteAsync(identificacion);
        return servicios.Select(ToDto).ToList();
    }

    public async Task<ServicioDto> CreateAsync(ServicioCreateDto dto)
    {
        // Integridad referencial: el cliente debe existir antes de poder contratarle un servicio.
        if (!await _clienteRepository.ExistsAsync(dto.Identificacion))
        {
            throw new RecursoNoEncontradoException(
                $"El cliente {dto.Identificacion} no existe. Debe registrarlo antes de contratar un servicio.");
        }

        if (await _servicioRepository.ExistsAsync(dto.Identificacion, dto.Servicio))
        {
            throw new RegistroExistenteException();
        }

        var servicio = new Servicio
        {
            Identificacion = dto.Identificacion,
            NombreServicio = dto.Servicio,
            FechaInicio = dto.FechaInicio!.Value,
            UltimaFacturacion = dto.UltimaFacturacion!.Value,
            UltimoPago = dto.UltimoPago
        };

        await _servicioRepository.AddAsync(servicio);
        await _servicioRepository.SaveChangesAsync();

        return ToDto(servicio);
    }

    public async Task<ServicioDto> UpdateAsync(string identificacion, string servicioNombre, ServicioUpdateDto dto)
    {
        var servicio = await _servicioRepository.GetByIdAsync(identificacion, servicioNombre)
            ?? throw new RecursoNoEncontradoException("El servicio contratado no existe para ese cliente");

        servicio.FechaInicio = dto.FechaInicio!.Value;
        servicio.UltimaFacturacion = dto.UltimaFacturacion!.Value;
        servicio.UltimoPago = dto.UltimoPago;

        _servicioRepository.Update(servicio);
        await _servicioRepository.SaveChangesAsync();

        return ToDto(servicio);
    }

    public async Task DeleteAsync(string identificacion, string servicioNombre)
    {
        var servicio = await _servicioRepository.GetByIdAsync(identificacion, servicioNombre)
            ?? throw new RecursoNoEncontradoException("El servicio contratado no existe para ese cliente");

        _servicioRepository.Remove(servicio);
        await _servicioRepository.SaveChangesAsync();
    }

    private static ServicioDto ToDto(Servicio servicio) => new()
    {
        Identificacion = servicio.Identificacion,
        Servicio = servicio.NombreServicio,
        FechaInicio = servicio.FechaInicio,
        UltimaFacturacion = servicio.UltimaFacturacion,
        UltimoPago = servicio.UltimoPago
    };
}
