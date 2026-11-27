using System.ComponentModel.DataAnnotations;

namespace Ec.Edu.Monster.Models;

public sealed class LoginViewModel
{
    [Required(ErrorMessage = "Ingrese su usuario.")]
    [StringLength(20, ErrorMessage = "El usuario debe tener como máximo {1} caracteres.")]
    [Display(Name = "Usuario")]
    public string UsuarioLogin { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingrese su contraseña.")]
    [StringLength(256, ErrorMessage = "La contraseña debe tener como máximo {1} caracteres.")]
    [DataType(DataType.Password)]
    [Display(Name = "Contraseña")]
    public string Clave { get; set; } = string.Empty;
}
