using System;
using System.Collections.Generic;

namespace Ec.Edu.Monster.Models;

public partial class PedepDepar
{
    public string PedepCodigo { get; set; } = null!;

    public string PedepDescri { get; set; } = null!;

    public virtual ICollection<PecarCargo> PecarCargos { get; set; } = new List<PecarCargo>();

    public virtual ICollection<PeperPerson> PeperPeople { get; set; } = new List<PeperPerson>();
}
