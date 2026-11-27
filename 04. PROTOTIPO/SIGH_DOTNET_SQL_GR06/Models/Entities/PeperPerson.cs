using System.Collections.Generic;

namespace SIGH_DOTNET_SQL_GR06.Models.Entities
{
    public class PeperPerson
    {
        public string PeperCodigo { get; set; } = string.Empty;
        public string PedepCodigo { get; set; }
        public string PeperApelli { get; set; } = string.Empty;
        public string PeperNombre { get; set; } = string.Empty;
        public string PeperEmail { get; set; } = string.Empty;

        public virtual PedepDepar PedepCodigoNavigation { get; set; }
        public virtual ICollection<XeusuUsuar> XeusuUsuarios { get; set; } = new List<XeusuUsuar>();
    }
}
