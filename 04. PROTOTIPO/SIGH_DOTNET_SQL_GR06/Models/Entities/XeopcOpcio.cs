using System.Collections.Generic;

namespace SIGH_DOTNET_SQL_GR06.Models.Entities
{
    public class XeopcOpcio
    {
        public string XeopcCodigo { get; set; } = string.Empty;
        public string XesisCodigo { get; set; } = string.Empty;
        public string XeopcDescri { get; set; } = string.Empty;

        public virtual XesisSiste XesisCodigoNavigation { get; set; }
        public virtual ICollection<XeoxpOpcpe> XeoxpOpcpes { get; set; } = new List<XeoxpOpcpe>();
    }
}
