using System;
using System.Collections.Generic;

namespace Ec.Edu.Monster.Models;

public partial class PeperPerson
{
    public string PeperCodigo { get; set; } = null!;

    public string? PedepCodigo { get; set; }

    public string PeperApelli { get; set; } = null!;

    public string PeperNombre { get; set; } = null!;

    public string PeperEmail { get; set; } = null!;

    public virtual PedepDepar? PedepCodigoNavigation { get; set; }

    public virtual ICollection<XeusuUsuar> XeusuUsuars { get; set; } = new List<XeusuUsuar>();
}
