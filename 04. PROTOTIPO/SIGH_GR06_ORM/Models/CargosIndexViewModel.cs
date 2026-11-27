using Microsoft.AspNetCore.Mvc.Rendering;

namespace Ec.Edu.Monster.Models;

public sealed record CargosIndexViewModel(
    IReadOnlyList<PecarCargo> Cargos,
    IReadOnlyList<SelectListItem> Departamentos,
    PecarCargo Cargo,
    bool Editando);
