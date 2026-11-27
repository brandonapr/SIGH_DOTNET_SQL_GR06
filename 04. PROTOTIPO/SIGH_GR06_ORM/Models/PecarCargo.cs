using System;
using System.Collections.Generic;

namespace Ec.Edu.Monster.Models;

public partial class PecarCargo
{
    public string PedepCodigo { get; set; } = null!;

    public string PecarCodigo { get; set; } = null!;

    public string PecarDescri { get; set; } = null!;

    public virtual PedepDepar PedepCodigoNavigation { get; set; } = null!;
}
