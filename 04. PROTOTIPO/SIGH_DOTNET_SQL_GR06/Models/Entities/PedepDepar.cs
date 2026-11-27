using System.Collections.Generic;

namespace SIGH_DOTNET_SQL_GR06.Models.Entities
{
    public class PedepDepar
    {
        public string PedepCodigo { get; set; } = string.Empty;
        public string PedepDescri { get; set; } = string.Empty;

        public virtual ICollection<PecarCargo> PecarCargos { get; set; } = new List<PecarCargo>();
        public virtual ICollection<PeperPerson> PeperPersonas { get; set; } = new List<PeperPerson>();
    }
}
