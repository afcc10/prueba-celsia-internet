using System.ComponentModel.DataAnnotations;

namespace CelsiaInternet.Api.Common;

/// <summary>
/// Valida que el valor pertenezca a una lista fija definida en <see cref="Catalogos"/>,
/// evitando duplicar los valores permitidos entre atributos.
/// </summary>
public class AllowedValuesFromAttribute : ValidationAttribute
{
    private readonly string[] _valoresPermitidos;

    public AllowedValuesFromAttribute(string catalogo)
    {
        _valoresPermitidos = catalogo switch
        {
            nameof(Catalogos.TiposIdentificacion) => Catalogos.TiposIdentificacion,
            nameof(Catalogos.Servicios) => Catalogos.Servicios,
            _ => throw new ArgumentException($"Catálogo desconocido: {catalogo}")
        };
    }

    public override bool IsValid(object? value)
    {
        if (value is not string texto || string.IsNullOrWhiteSpace(texto))
        {
            return false;
        }

        return _valoresPermitidos.Contains(texto);
    }

    public override string FormatErrorMessage(string name)
    {
        return $"El campo {name} debe ser uno de los siguientes valores: {string.Join(", ", _valoresPermitidos)}.";
    }
}
