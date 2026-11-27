namespace SIGH_DOTNET_SQL_GR06.Models.ViewModels
{
    public class ResultadoAcceso
    {
        public bool Correcto => Usuario != null;
        public UsuarioSesion Usuario { get; }
        public string Mensaje { get; }

        private ResultadoAcceso(UsuarioSesion usuario, string mensaje)
        {
            Usuario = usuario;
            Mensaje = mensaje;
        }

        public static ResultadoAcceso Ok(UsuarioSesion usuario) => new ResultadoAcceso(usuario, string.Empty);
        public static ResultadoAcceso Fallo(string mensaje) => new ResultadoAcceso(null, mensaje);
    }
}
