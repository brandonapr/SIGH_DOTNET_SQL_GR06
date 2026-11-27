using System;

namespace SIGH_DOTNET_SQL_GR06.Models.Entities
{
    public class XerecRecpa
    {
        public long XerecCodigo { get; set; }
        public string XeusuCodigo { get; set; } = string.Empty;
        public string XerecToken { get; set; } = string.Empty;
        public DateTime XerecFecexp { get; set; }
        public bool XerecUsado { get; set; }
        public DateTime XerecFeccre { get; set; }

        public virtual XeusuUsuar XeusuCodigoNavigation { get; set; }
    }
}
