using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Web.Mvc;
using SIGH_DOTNET_SQL_GR06.Filters;
using SIGH_DOTNET_SQL_GR06.Models.Entities;
using SIGH_DOTNET_SQL_GR06.Models.ViewModels;
using SIGH_DOTNET_SQL_GR06.Security;
using SIGH_DOTNET_SQL_GR06.Services;

namespace SIGH_DOTNET_SQL_GR06.Controllers
{
    [RequiereSesion]
    public class DepartamentosController : Controller
    {
        private const string ErrorDependencias = "No se puede eliminar el departamento porque tiene personal o cargos asociados.";
        private readonly DepartamentoService departamentoService = new DepartamentoService();

        [HttpGet]
        [Route("departamentos")]
        public ActionResult Listar()
        {
            ViewBag.Mensaje = TempData["mensajeTemporal"];
            ViewBag.Error = TempData["errorTemporal"];
            try
            {
                var lista = departamentoService.Listar();
                return View("Listar", lista);
            }
            catch (Exception ex)
            {
                Trace.TraceError("Error al consultar catálogo de departamentos: {0}", ex);
                ViewBag.ErrorCarga = "No fue posible cargar los departamentos. Intente nuevamente en unos minutos.";
                return View("Listar", new List<PedepDepar>());
            }
        }

        [HttpGet]
        [Route("departamentos/crear")]
        public ActionResult Crear()
        {
            return MostrarFormulario(new PedepDepar(), false, null);
        }

        [HttpPost]
        [Route("departamentos/crear")]
        [ValidateAntiForgeryToken]
        public ActionResult Crear(string codigo, string descripcion)
        {
            var departamento = LeerDepartamento(codigo, descripcion);
            string error = Validar(departamento);
            if (error != null) return MostrarFormulario(departamento, false, error);

            try
            {
                var resultado = departamentoService.Crear(departamento);
                if (resultado == DepartamentoService.EstadoCreacion.Duplicado)
                {
                    return MostrarFormulario(departamento, false, "Ya existe un departamento con este código.");
                }
                TempData["mensajeTemporal"] = $"El departamento {departamento.PedepCodigo} se creó correctamente.";
                return Redirect("~/departamentos");
            }
            catch (Exception ex)
            {
                Trace.TraceError("Error al crear departamento: {0}", ex);
                return MostrarFormulario(departamento, false, "No fue posible guardar el departamento. Intente nuevamente en unos minutos.");
            }
        }

        [HttpGet]
        [Route("departamentos/editar")]
        public ActionResult Editar(string id)
        {
            string codigo = Normalizar(id);
            if (!CodigoValido(codigo)) return HttpNotFound();

            try
            {
                var departamento = departamentoService.Buscar(codigo);
                if (departamento == null) return HttpNotFound();
                return MostrarFormulario(departamento, true, null);
            }
            catch (Exception ex)
            {
                Trace.TraceError("Error al cargar edición de departamento: {0}", ex);
                TempData["errorTemporal"] = "No fue posible cargar el departamento. Intente nuevamente en unos minutos.";
                return Redirect("~/departamentos");
            }
        }

        [HttpPost]
        [Route("departamentos/editar")]
        [ValidateAntiForgeryToken]
        public ActionResult Editar(string codigo, string descripcion, string version)
        {
            var departamento = LeerDepartamento(codigo, descripcion);
            string original = SeguridadFormulario.LeerDescripcion(Session, departamento.PedepCodigo, version);
            if (original == null)
            {
                TempData["errorTemporal"] = "El formulario de edición no es válido. Vuelva a abrir el departamento para continuar.";
                return Redirect("~/departamentos");
            }

            string error = Validar(departamento);
            if (error != null) return MostrarFormulario(departamento, true, error, version);

            try
            {
                var resultado = departamentoService.Editar(departamento, original);
                if (resultado == DepartamentoService.EstadoEdicion.Correcto)
                {
                    TempData["mensajeTemporal"] = $"El departamento {departamento.PedepCodigo} se actualizó correctamente.";
                    return Redirect("~/departamentos");
                }
                if (resultado == DepartamentoService.EstadoEdicion.NoExiste)
                {
                    return HttpNotFound();
                }

                var actual = departamentoService.Buscar(departamento.PedepCodigo);
                string descripcionActual = actual?.PedepDescri;
                string nuevaVersion = actual != null
                    ? SeguridadFormulario.Version(Session, actual.PedepCodigo, actual.PedepDescri)
                    : version;

                return MostrarFormulario(
                    departamento,
                    true,
                    "Otro usuario modificó este departamento. Revise la descripción actual y vuelva a guardar si desea aplicar sus cambios.",
                    nuevaVersion,
                    descripcionActual);
            }
            catch (Exception ex)
            {
                Trace.TraceError("Error al editar departamento: {0}", ex);
                return MostrarFormulario(departamento, true, "No fue posible actualizar el departamento. Intente nuevamente en unos minutos.", version);
            }
        }

        [HttpPost]
        [Route("departamentos/eliminar")]
        [ValidateAntiForgeryToken]
        public ActionResult Eliminar(string id)
        {
            string codigo = Normalizar(id);
            if (!CodigoValido(codigo))
            {
                TempData["errorTemporal"] = "Seleccione un departamento válido para eliminar.";
                return Redirect("~/departamentos");
            }

            try
            {
                var resultado = departamentoService.Eliminar(codigo);
                switch (resultado)
                {
                    case DepartamentoService.EstadoEliminacion.Eliminado:
                        TempData["mensajeTemporal"] = $"El departamento {codigo} se eliminó correctamente.";
                        break;
                    case DepartamentoService.EstadoEliminacion.NoExiste:
                        TempData["errorTemporal"] = "El departamento ya no existe.";
                        break;
                    case DepartamentoService.EstadoEliminacion.TieneDependencias:
                        TempData["errorTemporal"] = ErrorDependencias;
                        break;
                }
            }
            catch (Exception ex)
            {
                Trace.TraceError("Error al eliminar departamento: {0}", ex);
                TempData["errorTemporal"] = "No fue posible eliminar el departamento. Intente nuevamente en unos minutos.";
            }
            return Redirect("~/departamentos");
        }

        private ActionResult MostrarFormulario(PedepDepar departamento, bool edicion, string error, string versionReutilizada = null, string descripcionActual = null)
        {
            string version = edicion
                ? versionReutilizada ?? SeguridadFormulario.Version(Session, departamento.PedepCodigo, departamento.PedepDescri)
                : null;

            return View("Formulario", new DepartamentoFormViewModel
            {
                Departamento = departamento,
                Edicion = edicion,
                Error = error,
                Version = version,
                DescripcionActual = descripcionActual
            });
        }

        private static PedepDepar LeerDepartamento(string codigo, string descripcion) => new PedepDepar
        {
            PedepCodigo = Normalizar(codigo),
            PedepDescri = Normalizar(descripcion)
        };

        private static string Normalizar(string texto) => (texto ?? string.Empty).Trim().ToUpperInvariant();
        private static bool CodigoValido(string codigo) => !string.IsNullOrEmpty(codigo) && codigo.Length <= 3;

        private static string Validar(PedepDepar departamento)
        {
            if (!CodigoValido(departamento.PedepCodigo)) return "El código debe tener como máximo 3 caracteres.";
            if (string.IsNullOrWhiteSpace(departamento.PedepDescri) || departamento.PedepDescri.Length > 50)
                return "Ingrese la descripción del departamento (máximo 50 caracteres).";
            return null;
        }
    }
}
