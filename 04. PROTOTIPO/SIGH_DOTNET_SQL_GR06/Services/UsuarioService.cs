using System;
using System.Data.Entity;
using System.Linq;
using SIGH_DOTNET_SQL_GR06.Data;
using SIGH_DOTNET_SQL_GR06.Models.ViewModels;
using SIGH_DOTNET_SQL_GR06.Security;

namespace SIGH_DOTNET_SQL_GR06.Services
{
    public class UsuarioService
    {
        public ResultadoAcceso Ingresar(string codigo, string clave)
        {
            if (string.IsNullOrWhiteSpace(codigo) || string.IsNullOrWhiteSpace(clave))
            {
                return ResultadoAcceso.Fallo("Revise los datos de acceso e ingrese los campos requeridos.");
            }

            using (var db = new SighDbContext())
            using (var tx = db.Database.BeginTransaction(System.Data.IsolationLevel.Serializable))
            {
                try
                {
                    var usuario = db.Usuarios
                        .Include(u => u.PeperCodigoNavigation)
                        .Include(u => u.XeuxpUsupes.Select(x => x.XeperCodigoNavigation))
                        .FirstOrDefault(u => u.XeusuCodigo == codigo);

                    if (usuario == null)
                    {
                        tx.Commit();
                        return ResultadoAcceso.Fallo("El usuario ingresado no existe. Verifique sus datos.");
                    }

                    string estado = (usuario.XeestCodigo ?? string.Empty).Trim();
                    if (estado == "B")
                    {
                        tx.Commit();
                        return ResultadoAcceso.Fallo("La cuenta está bloqueada por exceso de intentos fallidos. Comuníquese con el administrador.");
                    }
                    if (estado == "I")
                    {
                        tx.Commit();
                        return ResultadoAcceso.Fallo("La cuenta está inactiva. Comuníquese con el administrador.");
                    }
                    if (estado != "A")
                    {
                        tx.Commit();
                        return ResultadoAcceso.Fallo("La cuenta no está habilitada para iniciar sesión. Comuníquese con el administrador.");
                    }

                    if (!SeguridadFormulario.TiempoConstante(usuario.XeusuPasswo, clave))
                    {
                        // Bloquea la cuenta automáticamente al alcanzar tres intentos fallidos consecutivos.
                        int intentos = Math.Min(3, (int)usuario.XeusuIntfal + 1);
                        usuario.XeusuIntfal = intentos;
                        usuario.XeestCodigo = intentos >= 3 ? "B" : "A";
                        usuario.XeusuFecmod = DateTime.Now;
                        db.SaveChanges();
                        tx.Commit();

                        if (intentos >= 3)
                        {
                            return ResultadoAcceso.Fallo("La cuenta ha sido bloqueada tras tres intentos fallidos consecutivos. Comuníquese con el administrador.");
                        }

                        int restantes = Math.Max(0, 3 - intentos);
                        string mensaje = restantes == 1
                            ? "Contraseña incorrecta. Le queda 1 intento antes del bloqueo."
                            : $"Contraseña incorrecta. Le quedan {restantes} intentos antes del bloqueo.";
                        return ResultadoAcceso.Fallo(mensaje);
                    }

                    usuario.XeusuIntfal = 0;
                    usuario.XeusuFecmod = DateTime.Now;
                    db.SaveChanges();

                    DateTime hoy = DateTime.Today;
                    var perfiles = usuario.XeuxpUsupes
                        .Where(a => a.XeuxpFecasi.Date <= hoy && (a.XeuxpFecret == null || a.XeuxpFecret.Value.Date >= hoy))
                        .Select(a => a.XeperCodigoNavigation)
                        .Select(p => string.IsNullOrWhiteSpace(p.XeperDescri) ? (p.XeperCodigo ?? string.Empty).Trim() : p.XeperDescri.Trim())
                        .Where(n => !string.IsNullOrWhiteSpace(n))
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .OrderBy(n => n, StringComparer.OrdinalIgnoreCase)
                        .ToList();

                    var persona = usuario.PeperCodigoNavigation;
                    string nombre = $"{persona.PeperNombre?.Trim()} {persona.PeperApelli?.Trim()}".Trim();
                    string rol = perfiles.Count == 0 ? "Sin perfil asignado" : string.Join(", ", perfiles);

                    tx.Commit();
                    return ResultadoAcceso.Ok(new UsuarioSesion(
                        usuario.XeusuCodigo.Trim(),
                        string.IsNullOrWhiteSpace(nombre) ? usuario.XeusuCodigo.Trim() : nombre,
                        rol));
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }
    }
}
