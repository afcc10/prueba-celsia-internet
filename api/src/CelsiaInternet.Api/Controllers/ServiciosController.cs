using CelsiaInternet.Api.Dtos;
using CelsiaInternet.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CelsiaInternet.Api.Controllers;

[ApiController]
[Route("api/servicios")]
public class ServiciosController : ControllerBase
{
    private readonly IServicioService _servicioService;

    public ServiciosController(IServicioService servicioService)
    {
        _servicioService = servicioService;
    }

    [HttpPost]
    public async Task<ActionResult<ServicioDto>> Create(ServicioCreateDto dto)
    {
        var creado = await _servicioService.CreateAsync(dto);
        return CreatedAtAction(
            nameof(ClientesController.GetServicios),
            "Clientes",
            new { identificacion = creado.Identificacion },
            creado);
    }

    [HttpPut("{identificacion}/{servicio}")]
    public async Task<ActionResult<ServicioDto>> Update(string identificacion, string servicio, ServicioUpdateDto dto)
    {
        return Ok(await _servicioService.UpdateAsync(identificacion, servicio, dto));
    }

    [HttpDelete("{identificacion}/{servicio}")]
    public async Task<IActionResult> Delete(string identificacion, string servicio)
    {
        await _servicioService.DeleteAsync(identificacion, servicio);
        return NoContent();
    }
}
