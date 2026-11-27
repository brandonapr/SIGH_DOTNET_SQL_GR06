using System;
using System.Collections.Generic;

namespace Ec.Edu.Monster.Models;

public partial class XesisSiste
{
    public string XesisCodigo { get; set; } = null!;

    public string XesisDescri { get; set; } = null!;

    public virtual ICollection<XeopcOpcio> XeopcOpcios { get; set; } = new List<XeopcOpcio>();
}
