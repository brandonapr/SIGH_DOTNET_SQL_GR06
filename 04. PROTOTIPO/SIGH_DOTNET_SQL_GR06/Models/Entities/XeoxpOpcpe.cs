using System;

namespace SIGH_DOTNET_SQL_GR06.Models.Entities
{
    public class XeoxpOpcpe
    {
        public string XeopcCodigo { get; set; } = string.Empty;
        public string XeperCodigo { get; set; } = string.Empty;
        public DateTime XeoxpFecasi { get; set; }
        public DateTime? XeoxpFecret { get; set; }

        public virtual XeopcOpcio XeopcCodigoNavigation { get; set; }
        public virtual XeperPerfi XeperCodigoNavigation { get; set; }
    }
}
