using System;
using System.Collections.Generic;

namespace SIGH_DOTNET_SQL_GR06.Models.Entities
{
    public class XeusuUsuar
    {
        public string XeusuCodigo { get; set; } = string.Empty;
        public string XeestCodigo { get; set; } = string.Empty;
        public string PeperCodigo { get; set; } = string.Empty;
        public string XeusuPasswo { get; set; } = string.Empty;
        public DateTime XeusuFeccre { get; set; }
        public DateTime? XeusuFecmod { get; set; }
        public decimal XeusuIntfal { get; set; }

        public virtual XeestEstad XeestCodigoNavigation { get; set; }
        public virtual PeperPerson PeperCodigoNavigation { get; set; }
        public virtual ICollection<XeuxpUsupe> XeuxpUsupes { get; set; } = new List<XeuxpUsupe>();
        public virtual ICollection<XerecRecpa> XerecRecpas { get; set; } = new List<XerecRecpa>();
    }
}
