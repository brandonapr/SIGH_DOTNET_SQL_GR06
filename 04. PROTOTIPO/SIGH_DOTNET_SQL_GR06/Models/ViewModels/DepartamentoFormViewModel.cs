using SIGH_DOTNET_SQL_GR06.Models.Entities;

namespace SIGH_DOTNET_SQL_GR06.Models.ViewModels
{
    public class DepartamentoFormViewModel
    {
        public PedepDepar Departamento { get; set; } = new PedepDepar();
        public bool Edicion { get; set; }
        public string Error { get; set; }
        public string Version { get; set; }
        public string DescripcionActual { get; set; }
    }
}
