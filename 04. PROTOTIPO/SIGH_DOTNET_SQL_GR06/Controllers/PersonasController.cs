using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.Mvc;
using SIGH_DOTNET_SQL_GR06.Filters;
using SIGH_DOTNET_SQL_GR06.Models.Entities;
using SIGH_DOTNET_SQL_GR06.Models.ViewModels;
using SIGH_DOTNET_SQL_GR06.Services;

namespace SIGH_DOTNET_SQL_GR06.Controllers
{
    [RequiereSesion]
    public class PersonasController : Controller
    {
        private readonly PersonaService personaService = new PersonaService();
        private readonly DepartamentoService departamentoService = new DepartamentoService();

        [HttpGet]
        [Route("persona")]
        public ActionResult Index(string codigo, string modo, string nav, string tab)
        {
            try
            {
                var personas = personaService.Listar();
                string cod = Valor(codigo);
                string mod = Valor(modo);
                string navegacion = Valor(nav);
                bool nuevo = mod == "nuevo";
                bool listar = mod == "listar";

                int indice = personas.FindIndex(p => string.Equals(p.PeperCodigo, cod, StringComparison.OrdinalIgnoreCase));
                if (!nuevo && personas.Count > 0)
                {
                    switch (navegacion)
                    {
                        case "primero":
                            indice = 0;
                            break;
                        case "ultimo":
                            indice = personas.Count - 1;
                            break;
                        case "anterior":
                            indice = indice < 0 ? personas.Count - 1 : Math.Max(0, indice - 1);
                            break;
                        case "siguiente":
                            indice = Math.Min(personas.Count - 1, indice + 1);
                            break;
                    }
                }

                PeperPerson actual = nuevo || indice < 0 ? null : personas[indice];
                string error = !nuevo && !string.IsNullOrEmpty(cod) && actual == null ? "La persona no existe." : null;
                string mensaje = TempData["mensajePersona"] as string;

                return Mostrar(personas, actual, Departamento(actual), nuevo, listar, tab, mensaje, error);
            }
            catch (Exception ex)
            {
                return ErrorCarga(tab, ex);
            }
        }

        [HttpPost]
        [Route("persona")]
        [ValidateAntiForgeryToken]
        public ActionResult Guardar(string accion, string codigo, string apellidos, string nombres, string email, string departamento, string tab)
        {
            string act = Valor(accion);
            string cod = Valor(codigo);
            bool nuevo = string.IsNullOrEmpty(cod);
            string dep = Valor(departamento).ToUpperInvariant();
            string pestanaActiva = Pestana(tab);

            var datos = new PeperPerson
            {
                PeperCodigo = cod,
                PeperApelli = Valor(apellidos),
                PeperNombre = Valor(nombres),
                PeperEmail = Valor(email)
            };

            try
            {
                if (act == "eliminar" && !nuevo)
                {
                    var resEliminar = personaService.Eliminar(cod);
                    if (resEliminar != PersonaService.Resultado.Correcto)
                    {
                        var lista = personaService.Listar();
                        var actual = lista.FirstOrDefault(p => string.Equals(p.PeperCodigo, cod, StringComparison.OrdinalIgnoreCase));
                        return Mostrar(lista, actual, Departamento(actual), false, false, pestanaActiva, null, Mensaje(resEliminar));
                    }
                }
                else if (act == "guardar")
                {
                    string error = Validar(datos, dep);
                    if (error == null)
                    {
                        var resGuardar = personaService.Guardar(datos, dep, nuevo);
                        if (resGuardar != PersonaService.Resultado.Correcto) error = Mensaje(resGuardar);
                    }
                    if (error != null)
                    {
                        if (error.IndexOf("correo", StringComparison.OrdinalIgnoreCase) >= 0) pestanaActiva = "contacto";
                        return Mostrar(personaService.Listar(), datos, dep, nuevo, false, pestanaActiva, null, error);
                    }
                }
                else
                {
                    return new HttpStatusCodeResult(400);
                }

                TempData["mensajePersona"] = act == "eliminar"
                    ? "La persona se eliminó correctamente."
                    : nuevo ? "La persona se registró correctamente." : "La persona se actualizó correctamente.";
                return Redirect($"~/persona?tab={pestanaActiva}");
            }
            catch (Exception ex)
            {
                return ErrorCarga(pestanaActiva, ex);
            }
        }

        private ActionResult Mostrar(List<PeperPerson> personas, PeperPerson actual, string departamento, bool nuevo, bool listar, string tab, string mensaje, string error)
        {
            return View("Index", new PersonaIndexViewModel
            {
                Persona = actual,
                DepartamentoSeleccionado = departamento,
                Departamentos = departamentoService.Listar(),
                Personas = listar ? personas : new List<PeperPerson>(),
                Nuevo = nuevo,
                Bloqueado = actual == null && !nuevo,
                Listar = listar,
                Total = personas.Count,
                SiguienteCodigo = nuevo ? PersonaService.SiguienteCodigo(personas.Select(p => p.PeperCodigo)) : string.Empty,
                Tab = Pestana(tab),
                Mensaje = mensaje,
                Error = error
            });
        }

        private ActionResult ErrorCarga(string tab, Exception ex)
        {
            Trace.TraceError("Error en mantenimiento de personal: {0}", ex);
            return View("Index", new PersonaIndexViewModel
            {
                Bloqueado = true,
                ErrorCarga = true,
                Tab = Pestana(tab),
                Error = "No fue posible completar la operación. Revise la conexión a la base de datos e intente nuevamente."
            });
        }

        private static string Departamento(PeperPerson p) => p?.PedepCodigoNavigation?.PedepCodigo ?? p?.PedepCodigo ?? string.Empty;
        private static string Valor(string texto) => (texto ?? string.Empty).Trim();
        private static string Pestana(string tab) => Valor(tab) == "contacto" ? "contacto" : "laborales";

        private static string Validar(PeperPerson p, string dep)
        {
            if (p.PeperCodigo.Length > 6) return "Código inválido.";
            if (string.IsNullOrEmpty(p.PeperApelli) || p.PeperApelli.Length > 50) return "Ingrese apellidos de hasta 50 caracteres.";
            if (string.IsNullOrEmpty(p.PeperNombre) || p.PeperNombre.Length > 50) return "Ingrese nombres de hasta 50 caracteres.";
            if (p.PeperEmail.Length > 100 || !Regex.IsMatch(p.PeperEmail, @"^[^\s@]+@[^\s@]+\.[^\s@]+$"))
                return "Ingrese un correo electrónico válido de hasta 100 caracteres.";
            if (dep.Length > 3) return "Departamento inválido.";
            return null;
        }

        private static string Mensaje(PersonaService.Resultado r)
        {
            switch (r)
            {
                case PersonaService.Resultado.NoExiste: return "La persona no existe.";
                case PersonaService.Resultado.EmailDuplicado: return "El correo electrónico ya está registrado.";
                case PersonaService.Resultado.DepartamentoInvalido: return "El departamento seleccionado no existe.";
                case PersonaService.Resultado.EnUso: return "No se puede eliminar la persona porque tiene usuarios o registros asociados.";
                case PersonaService.Resultado.SinCodigos: return "No hay códigos de personal disponibles.";
                case PersonaService.Resultado.Conflicto: return "Los datos entran en conflicto con otro registro. Revise el correo y vuelva a intentar.";
                default: return "No se pudo completar la operación.";
            }
        }
    }
}
