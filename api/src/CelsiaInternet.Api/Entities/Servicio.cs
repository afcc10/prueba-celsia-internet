namespace CelsiaInternet.Api.Entities;

public class Servicio
{
    public string Identificacion { get; set; } = string.Empty;
    public string NombreServicio { get; set; } = string.Empty;
    public DateOnly FechaInicio { get; set; }
    public DateOnly UltimaFacturacion { get; set; }
    public int UltimoPago { get; set; }

    public Cliente? Cliente { get; set; }
}
