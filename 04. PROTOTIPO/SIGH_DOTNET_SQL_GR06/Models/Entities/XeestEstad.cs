using System.Collections.Generic;

namespace SIGH_DOTNET_SQL_GR06.Models.Entities
{
    public class XeestEstad
    {
        public string XeestCodigo { get; set; } = string.Empty;
        public string XeestDescri { get; set; } = string.Empty;

        public virtual ICollection<XeusuUsuar> XeusuUsuarios { get; set; } = new List<XeusuUsuar>();
    }
}
