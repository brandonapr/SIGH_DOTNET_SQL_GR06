using System.Collections.Generic;

namespace SIGH_DOTNET_SQL_GR06.Models.Entities
{
    public class XesisSiste
    {
        public string XesisCodigo { get; set; } = string.Empty;
        public string XesisDescri { get; set; } = string.Empty;

        public virtual ICollection<XeopcOpcio> XeopcOpciones { get; set; } = new List<XeopcOpcio>();
    }
}
