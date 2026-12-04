using System.ComponentModel.DataAnnotations;

namespace Application.Helpers;

// Valida se o idioma enviado está na lista do IdiomaHelper
public class IdiomaSuportadoAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
        => value is null || IdiomaHelper.EhSuportado(value as string);
}
