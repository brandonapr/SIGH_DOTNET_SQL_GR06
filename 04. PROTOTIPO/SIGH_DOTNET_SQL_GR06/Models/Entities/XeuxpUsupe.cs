using System;

namespace SIGH_DOTNET_SQL_GR06.Models.Entities
{
    public class XeuxpUsupe
    {
        public string XeusuCodigo { get; set; } = string.Empty;
        public string XeperCodigo { get; set; } = string.Empty;
        public DateTime XeuxpFecasi { get; set; }
        public DateTime? XeuxpFecret { get; set; }

        public virtual XeusuUsuar XeusuCodigoNavigation { get; set; }
        public virtual XeperPerfi XeperCodigoNavigation { get; set; }
    }
}
