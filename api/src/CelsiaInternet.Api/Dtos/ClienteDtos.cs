using System.ComponentModel.DataAnnotations;
using CelsiaInternet.Api.Common;

namespace CelsiaInternet.Api.Dtos;

public record ClienteCreateDto
{
    [Required, StringLength(20, MinimumLength = 1)]
    public string Identificacion { get; init; } = string.Empty;

    [Required, StringLength(80, MinimumLength = 1)]
    public string Nombres { get; init; } = string.Empty;

    [Required, StringLength(80, MinimumLength = 1)]
    public string Apellidos { get; init; } = string.Empty;

    [Required, AllowedValuesFrom(nameof(Catalogos.TiposIdentificacion))]
    public string TipoIdentificacion { get; init; } = string.Empty;

    [Required(ErrorMessage = "La fecha de nacimiento es obligatoria")]
    public DateOnly? FechaNacimiento { get; init; }

    [Required, StringLength(20, MinimumLength = 1)]
    public string NumeroCelular { get; init; } = string.Empty;

    [Required, EmailAddress, StringLength(80)]
    public string CorreoElectronico { get; init; } = string.Empty;
}

public record ClienteUpdateDto
{
    [Required, StringLength(80, MinimumLength = 1)]
    public string Nombres { get; init; } = string.Empty;

    [Required, StringLength(80, MinimumLength = 1)]
    public string Apellidos { get; init; } = string.Empty;

    [Required, AllowedValuesFrom(nameof(Catalogos.TiposIdentificacion))]
    public string TipoIdentificacion { get; init; } = string.Empty;

    [Required(ErrorMessage = "La fecha de nacimiento es obligatoria")]
    public DateOnly? FechaNacimiento { get; init; }

    [Required, StringLength(20, MinimumLength = 1)]
    public string NumeroCelular { get; init; } = string.Empty;

    [Required, EmailAddress, StringLength(80)]
    public string CorreoElectronico { get; init; } = string.Empty;
}

public record ClienteDto
{
    public string Identificacion { get; init; } = string.Empty;
    public string Nombres { get; init; } = string.Empty;
    public string Apellidos { get; init; } = string.Empty;
    public string TipoIdentificacion { get; init; } = string.Empty;
    public DateOnly FechaNacimiento { get; init; }
    public string NumeroCelular { get; init; } = string.Empty;
    public string CorreoElectronico { get; init; } = string.Empty;
}

public record ClienteDetalleDto : ClienteDto
{
    public List<ServicioDto> Servicios { get; init; } = new();
}
