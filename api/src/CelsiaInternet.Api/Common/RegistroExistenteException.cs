namespace CelsiaInternet.Api.Common;

/// <summary>
/// Se lanza cuando se intenta crear un registro cuya clave (primaria o de integridad
/// referencial) ya existe. El middleware global la traduce a HTTP 409.
/// </summary>
public class RegistroExistenteException : Exception
{
    public RegistroExistenteException() : base("El registro ya existe")
    {
    }
}

/// <summary>
/// Se lanza cuando se referencia un cliente que no existe (integridad referencial).
/// </summary>
public class RecursoNoEncontradoException : Exception
{
    public RecursoNoEncontradoException(string mensaje) : base(mensaje)
    {
    }
}
