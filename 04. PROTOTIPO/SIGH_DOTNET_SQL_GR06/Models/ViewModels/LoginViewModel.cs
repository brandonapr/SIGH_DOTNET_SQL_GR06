namespace SIGH_DOTNET_SQL_GR06.Models.ViewModels
{
    public class LoginViewModel
    {
        public string UsuarioLogin { get; set; } = string.Empty;
        public string Clave { get; set; } = string.Empty;
        public string Error { get; set; }
    }
}
