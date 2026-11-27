using System;
using System.Collections.Generic;

namespace Ec.Edu.Monster.Models;

public partial class XeestEstad
{
    public string XeestCodigo { get; set; } = null!;

    public string XeestDescri { get; set; } = null!;

    public virtual ICollection<XeusuUsuar> XeusuUsuars { get; set; } = new List<XeusuUsuar>();
}
