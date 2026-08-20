using CelsiaInternet.Api.Common;
using CelsiaInternet.Api.Dtos;
using CelsiaInternet.Api.Entities;
using CelsiaInternet.Api.Repositories;

namespace CelsiaInternet.Api.Services;

public class ClienteService : IClienteService
{
    private readonly IClienteRepository _clienteRepository;

    public ClienteService(IClienteRepository clienteRepository)
    {
        _clienteRepository = clienteRepository;
    }

    public async Task<List<ClienteDto>> GetAllAsync()
    {
        var clientes = await _clienteRepository.GetAllAsync();
        return clientes.Select(ToDto).ToList();
    }

    public async Task<ClienteDto?> GetByIdAsync(string identificacion)
    {
        var cliente = await _clienteRepository.GetByIdAsync(identificacion);
        return cliente is null ? null : ToDto(cliente);
    }

    public async Task<ClienteDetalleDto?> GetDetalleAsync(string identificacion)
    {
        var cliente = await _clienteRepository.GetByIdWithServiciosAsync(identificacion);
        if (cliente is null)
        {
            return null;
        }

        return new ClienteDetalleDto
        {
            Identificacion = cliente.Identificacion,
            Nombres = cliente.Nombres,
            Apellidos = cliente.Apellidos,
            TipoIdentificacion = cliente.TipoIdentificacion,
            FechaNacimiento = cliente.FechaNacimiento,
            NumeroCelular = cliente.NumeroCelular,
            CorreoElectronico = cliente.CorreoElectronico,
            Servicios = cliente.Servicios.Select(s => new ServicioDto
            {
                Identificacion = s.Identificacion,
                Servicio = s.NombreServicio,
                FechaInicio = s.FechaInicio,
                UltimaFacturacion = s.UltimaFacturacion,
                UltimoPago = s.UltimoPago
            }).ToList()
        };
    }

    public async Task<ClienteDto> CreateAsync(ClienteCreateDto dto)
    {
        if (await _clienteRepository.ExistsAsync(dto.Identificacion))
        {
            throw new RegistroExistenteException();
        }

        var cliente = new Cliente
        {
            Identificacion = dto.Identificacion,
            Nombres = dto.Nombres,
            Apellidos = dto.Apellidos,
            TipoIdentificacion = dto.TipoIdentificacion,
            FechaNacimiento = dto.FechaNacimiento!.Value,
            NumeroCelular = dto.NumeroCelular,
            CorreoElectronico = dto.CorreoElectronico
        };

        await _clienteRepository.AddAsync(cliente);
        await _clienteRepository.SaveChangesAsync();

        return ToDto(cliente);
    }

    public async Task<ClienteDto> UpdateAsync(string identificacion, ClienteUpdateDto dto)
    {
        var cliente = await _clienteRepository.GetByIdAsync(identificacion)
            ?? throw new RecursoNoEncontradoException($"El cliente {identificacion} no existe");

        cliente.Nombres = dto.Nombres;
        cliente.Apellidos = dto.Apellidos;
        cliente.TipoIdentificacion = dto.TipoIdentificacion;
        cliente.FechaNacimiento = dto.FechaNacimiento!.Value;
        cliente.NumeroCelular = dto.NumeroCelular;
        cliente.CorreoElectronico = dto.CorreoElectronico;

        _clienteRepository.Update(cliente);
        await _clienteRepository.SaveChangesAsync();

        return ToDto(cliente);
    }

    public async Task DeleteAsync(string identificacion)
    {
        var cliente = await _clienteRepository.GetByIdAsync(identificacion)
            ?? throw new RecursoNoEncontradoException($"El cliente {identificacion} no existe");

        _clienteRepository.Remove(cliente);
        await _clienteRepository.SaveChangesAsync();
    }

    private static ClienteDto ToDto(Cliente cliente) => new()
    {
        Identificacion = cliente.Identificacion,
        Nombres = cliente.Nombres,
        Apellidos = cliente.Apellidos,
        TipoIdentificacion = cliente.TipoIdentificacion,
        FechaNacimiento = cliente.FechaNacimiento,
        NumeroCelular = cliente.NumeroCelular,
        CorreoElectronico = cliente.CorreoElectronico
    };
}
