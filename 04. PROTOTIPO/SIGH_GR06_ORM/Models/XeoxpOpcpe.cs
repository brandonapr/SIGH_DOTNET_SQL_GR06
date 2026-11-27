using System;
using System.Collections.Generic;

namespace Ec.Edu.Monster.Models;

public partial class XeoxpOpcpe
{
    public string XeopcCodigo { get; set; } = null!;

    public string XeperCodigo { get; set; } = null!;

    public DateOnly XeoxpFecasi { get; set; }

    public DateOnly? XeoxpFecret { get; set; }

    public virtual XeopcOpcio XeopcCodigoNavigation { get; set; } = null!;

    public virtual XeperPerfi XeperCodigoNavigation { get; set; } = null!;
}
