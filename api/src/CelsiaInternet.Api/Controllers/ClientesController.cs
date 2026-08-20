using CelsiaInternet.Api.Dtos;
using CelsiaInternet.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CelsiaInternet.Api.Controllers;

[ApiController]
[Route("api/clientes")]
public class ClientesController : ControllerBase
{
    private readonly IClienteService _clienteService;
    private readonly IServicioService _servicioService;

    public ClientesController(IClienteService clienteService, IServicioService servicioService)
    {
        _clienteService = clienteService;
        _servicioService = servicioService;
    }

    [HttpGet]
    public async Task<ActionResult<List<ClienteDto>>> GetAll()
    {
        return Ok(await _clienteService.GetAllAsync());
    }

    [HttpGet("{identificacion}")]
    public async Task<ActionResult<ClienteDto>> GetById(string identificacion)
    {
        var cliente = await _clienteService.GetByIdAsync(identificacion);
        return cliente is null ? NotFound(new { mensaje = $"El cliente {identificacion} no existe" }) : Ok(cliente);
    }

    /// <summary>Consulta por identificación: datos del cliente + servicios contratados.</summary>
    [HttpGet("{identificacion}/detalle")]
    public async Task<ActionResult<ClienteDetalleDto>> GetDetalle(string identificacion)
    {
        var detalle = await _clienteService.GetDetalleAsync(identificacion);
        return detalle is null ? NotFound(new { mensaje = $"El cliente {identificacion} no existe" }) : Ok(detalle);
    }

    [HttpGet("{identificacion}/servicios")]
    public async Task<ActionResult<List<ServicioDto>>> GetServicios(string identificacion)
    {
        return Ok(await _servicioService.GetByClienteAsync(identificacion));
    }

    [HttpPost]
    public async Task<ActionResult<ClienteDto>> Create(ClienteCreateDto dto)
    {
        var creado = await _clienteService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { identificacion = creado.Identificacion }, creado);
    }

    [HttpPut("{identificacion}")]
    public async Task<ActionResult<ClienteDto>> Update(string identificacion, ClienteUpdateDto dto)
    {
        return Ok(await _clienteService.UpdateAsync(identificacion, dto));
    }

    [HttpDelete("{identificacion}")]
    public async Task<IActionResult> Delete(string identificacion)
    {
        await _clienteService.DeleteAsync(identificacion);
        return NoContent();
    }
}
