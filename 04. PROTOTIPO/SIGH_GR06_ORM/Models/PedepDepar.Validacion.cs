using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace Ec.Edu.Monster.Models;

[ModelMetadataType(typeof(PedepDeparValidacion))]
public partial class PedepDepar
{
}

public sealed class PedepDeparValidacion
{
    [Required(ErrorMessage = "Ingrese el código del departamento.")]
    [StringLength(3, ErrorMessage = "El código debe tener como máximo {1} caracteres.")]
    [Display(Name = "Código")]
    public string PedepCodigo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingrese la descripción del departamento.")]
    [StringLength(50, ErrorMessage = "La descripción debe tener como máximo {1} caracteres.")]
    [Display(Name = "Descripción")]
    public string PedepDescri { get; set; } = string.Empty;
}
