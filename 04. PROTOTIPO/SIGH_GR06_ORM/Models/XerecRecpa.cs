using System;
using System.Collections.Generic;

namespace Ec.Edu.Monster.Models;

public partial class XerecRecpa
{
    public long XerecCodigo { get; set; }

    public string XeusuCodigo { get; set; } = null!;

    public string XerecToken { get; set; } = null!;

    public DateTime XerecFecexp { get; set; }

    public bool XerecUsado { get; set; }

    public DateTime XerecFeccre { get; set; }

    public virtual XeusuUsuar XeusuCodigoNavigation { get; set; } = null!;
}
