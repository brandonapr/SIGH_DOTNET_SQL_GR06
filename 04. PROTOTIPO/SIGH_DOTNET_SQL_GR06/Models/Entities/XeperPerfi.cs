using System.Collections.Generic;

namespace SIGH_DOTNET_SQL_GR06.Models.Entities
{
    public class XeperPerfi
    {
        public string XeperCodigo { get; set; } = string.Empty;
        public string XeperDescri { get; set; } = string.Empty;
        public string XeperObserv { get; set; }

        public virtual ICollection<XeuxpUsupe> XeuxpUsupes { get; set; } = new List<XeuxpUsupe>();
        public virtual ICollection<XeoxpOpcpe> XeoxpOpcpes { get; set; } = new List<XeoxpOpcpe>();
    }
}
