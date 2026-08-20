using System.ComponentModel.DataAnnotations;
using CelsiaInternet.Api.Common;

namespace CelsiaInternet.Api.Dtos;

public record ServicioCreateDto
{
    [Required, StringLength(20, MinimumLength = 1)]
    public string Identificacion { get; init; } = string.Empty;

    [Required, AllowedValuesFrom(nameof(Catalogos.Servicios))]
    public string Servicio { get; init; } = string.Empty;

    [Required(ErrorMessage = "La fecha de inicio es obligatoria")]
    public DateOnly? FechaInicio { get; init; }

    [Required(ErrorMessage = "La fecha de última facturación es obligatoria")]
    public DateOnly? UltimaFacturacion { get; init; }

    [Range(0, int.MaxValue, ErrorMessage = "El último pago no puede ser negativo")]
    public int UltimoPago { get; init; }
}

public record ServicioUpdateDto
{
    [Required(ErrorMessage = "La fecha de inicio es obligatoria")]
    public DateOnly? FechaInicio { get; init; }

    [Required(ErrorMessage = "La fecha de última facturación es obligatoria")]
    public DateOnly? UltimaFacturacion { get; init; }

    [Range(0, int.MaxValue, ErrorMessage = "El último pago no puede ser negativo")]
    public int UltimoPago { get; init; }
}

public record ServicioDto
{
    public string Identificacion { get; init; } = string.Empty;
    public string Servicio { get; init; } = string.Empty;
    public DateOnly FechaInicio { get; init; }
    public DateOnly UltimaFacturacion { get; init; }
    public int UltimoPago { get; init; }
}
