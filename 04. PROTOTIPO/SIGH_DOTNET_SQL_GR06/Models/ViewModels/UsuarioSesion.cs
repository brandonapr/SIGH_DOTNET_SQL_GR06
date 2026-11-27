using System;

namespace SIGH_DOTNET_SQL_GR06.Models.ViewModels
{
    [Serializable]
    public class UsuarioSesion
    {
        public string Codigo { get; }
        public string NombreCompleto { get; }
        public string Rol { get; }

        public UsuarioSesion(string codigo, string nombreCompleto, string rol)
        {
            Codigo = codigo;
            NombreCompleto = nombreCompleto;
            Rol = rol;
        }
    }
}
