using System;
using System.Collections.Generic;

namespace Ec.Edu.Monster.Models;

public partial class XeperPerfi
{
    public string XeperCodigo { get; set; } = null!;

    public string XeperDescri { get; set; } = null!;

    public string? XeperObserv { get; set; }

    public virtual ICollection<XeoxpOpcpe> XeoxpOpcpes { get; set; } = new List<XeoxpOpcpe>();

    public virtual ICollection<XeuxpUsupe> XeuxpUsupes { get; set; } = new List<XeuxpUsupe>();
}
