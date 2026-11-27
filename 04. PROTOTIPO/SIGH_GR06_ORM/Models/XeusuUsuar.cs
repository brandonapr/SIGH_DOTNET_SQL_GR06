using System;
using System.Collections.Generic;

namespace Ec.Edu.Monster.Models;

public partial class XeusuUsuar
{
    public string XeusuCodigo { get; set; } = null!;

    public string XeestCodigo { get; set; } = null!;

    public string PeperCodigo { get; set; } = null!;

    public string XeusuPasswo { get; set; } = null!;

    public DateTime XeusuFeccre { get; set; }

    public DateTime? XeusuFecmod { get; set; }

    public decimal XeusuIntfal { get; set; }

    public virtual PeperPerson PeperCodigoNavigation { get; set; } = null!;

    public virtual XeestEstad XeestCodigoNavigation { get; set; } = null!;

    public virtual ICollection<XerecRecpa> XerecRecpas { get; set; } = new List<XerecRecpa>();

    public virtual ICollection<XeuxpUsupe> XeuxpUsupes { get; set; } = new List<XeuxpUsupe>();
}
