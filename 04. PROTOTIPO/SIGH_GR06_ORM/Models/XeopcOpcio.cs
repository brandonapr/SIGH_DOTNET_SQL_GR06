using System;
using System.Collections.Generic;

namespace Ec.Edu.Monster.Models;

public partial class XeopcOpcio
{
    public string XeopcCodigo { get; set; } = null!;

    public string XesisCodigo { get; set; } = null!;

    public string XeopcDescri { get; set; } = null!;

    public virtual ICollection<XeoxpOpcpe> XeoxpOpcpes { get; set; } = new List<XeoxpOpcpe>();

    public virtual XesisSiste XesisCodigoNavigation { get; set; } = null!;
}
