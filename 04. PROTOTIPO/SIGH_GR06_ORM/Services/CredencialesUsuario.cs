using Ec.Edu.Monster.Models;
using Microsoft.AspNetCore.Identity;

namespace SIGH_GR06_ORM.Services;

internal static class CredencialesUsuario
{
    private const string Prefijo = "$sigh$";
    private static readonly PasswordHasher<XeusuUsuar> Hasher = new();

    public static bool Verificar(XeusuUsuar usuario, string clave)
    {
        var almacenada = usuario.XeusuPasswo;
        if (!almacenada.StartsWith(Prefijo, StringComparison.Ordinal))
        {
            return string.Equals(almacenada, clave, StringComparison.Ordinal);
        }

        try
        {
            return Hasher.VerifyHashedPassword(usuario, almacenada[Prefijo.Length..], clave)
                is PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded;
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
