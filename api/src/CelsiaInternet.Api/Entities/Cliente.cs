namespace CelsiaInternet.Api.Entities;

public class Cliente
{
    public string Identificacion { get; set; } = string.Empty;
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string TipoIdentificacion { get; set; } = string.Empty;
    public DateOnly FechaNacimiento { get; set; }
    public string NumeroCelular { get; set; } = string.Empty;
    public string CorreoElectronico { get; set; } = string.Empty;

    public ICollection<Servicio> Servicios { get; set; } = new List<Servicio>();
}
