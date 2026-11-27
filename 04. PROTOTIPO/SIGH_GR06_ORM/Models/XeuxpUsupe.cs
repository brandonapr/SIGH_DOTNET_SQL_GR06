using System;
using System.Collections.Generic;

namespace Ec.Edu.Monster.Models;

public partial class XeuxpUsupe
{
    public string XeusuCodigo { get; set; } = null!;

    public string XeperCodigo { get; set; } = null!;

    public DateOnly XeuxpFecasi { get; set; }

    public DateOnly? XeuxpFecret { get; set; }

    public virtual XeperPerfi XeperCodigoNavigation { get; set; } = null!;

    public virtual XeusuUsuar XeusuCodigoNavigation { get; set; } = null!;
}
