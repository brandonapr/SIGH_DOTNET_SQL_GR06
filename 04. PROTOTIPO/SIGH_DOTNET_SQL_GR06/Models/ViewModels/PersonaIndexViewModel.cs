using System.Collections.Generic;
using SIGH_DOTNET_SQL_GR06.Models.Entities;

namespace SIGH_DOTNET_SQL_GR06.Models.ViewModels
{
    public class PersonaIndexViewModel
    {
        public PeperPerson Persona { get; set; }
        public string DepartamentoSeleccionado { get; set; } = string.Empty;
        public IReadOnlyList<PedepDepar> Departamentos { get; set; } = new List<PedepDepar>();
        public IReadOnlyList<PeperPerson> Personas { get; set; } = new List<PeperPerson>();
        public bool Nuevo { get; set; }
        public bool Bloqueado { get; set; }
        public bool Listar { get; set; }
        public bool ErrorCarga { get; set; }
        public int Total { get; set; }
        public string SiguienteCodigo { get; set; } = string.Empty;
        public string Tab { get; set; } = "laborales";
        public string Mensaje { get; set; }
        public string Error { get; set; }
    }
}
