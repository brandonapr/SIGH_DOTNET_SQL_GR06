using System.Collections.Generic;
using SIGH_DOTNET_SQL_GR06.Models.Entities;

namespace SIGH_DOTNET_SQL_GR06.Models.ViewModels
{
    public class CargosIndexViewModel
    {
        public IReadOnlyList<PecarCargo> Cargos { get; }
        public IReadOnlyList<PedepDepar> Departamentos { get; }
        public PecarCargo Cargo { get; }
        public bool Editando { get; }

        public CargosIndexViewModel(
            IReadOnlyList<PecarCargo> cargos,
            IReadOnlyList<PedepDepar> departamentos,
            PecarCargo cargo,
            bool editando)
        {
            Cargos = cargos;
            Departamentos = departamentos;
            Cargo = cargo ?? new PecarCargo();
            Editando = editando;
        }
    }
}
