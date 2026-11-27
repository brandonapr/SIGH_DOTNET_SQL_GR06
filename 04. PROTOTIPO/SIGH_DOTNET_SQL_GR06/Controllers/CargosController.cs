using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Web.Mvc;
using SIGH_DOTNET_SQL_GR06.Filters;
using SIGH_DOTNET_SQL_GR06.Models.Entities;
using SIGH_DOTNET_SQL_GR06.Models.ViewModels;
using SIGH_DOTNET_SQL_GR06.Services;

namespace SIGH_DOTNET_SQL_GR06.Controllers
{
    [RequiereSesion]
    public class CargosController : Controller
    {
        private const string DepartamentoNoExiste = "El departamento seleccionado ya no existe.";
        private const string CargoDuplicado = "Ya existe un cargo con este código en el departamento seleccionado.";
        private readonly CargoService cargoService = new CargoService();

        [HttpGet]
        [Route("cargos")]
        public ActionResult Index()
        {
            return MostrarCatalogo(new PecarCargo(), false);
        }

        [HttpGet]
        [Route("cargos/crear")]
        public ActionResult Crear()
        {
            return MostrarFormulario(new PecarCargo(), false, false);
        }

        [HttpPost]
        [Route("cargos/crear")]
        [ValidateAntiForgeryToken]
        public ActionResult Crear(string PedepCodigo, string PecarCodigo, string PecarDescri, string desdeCatalogo)
        {
            var cargo = LeerCargo(PedepCodigo, PecarCodigo, PecarDescri);
            bool enCatalogo = "true".Equals(desdeCatalogo, StringComparison.OrdinalIgnoreCase);

            if (!Validar(cargo)) return MostrarFormulario(cargo, enCatalogo, false);

            try
            {
                var resultado = cargoService.Crear(cargo);
                if (resultado == CargoService.EstadoCreacion.DepartamentoNoExiste)
                {
                    ViewBag.ErrorDep = DepartamentoNoExiste;
                    return MostrarFormulario(cargo, enCatalogo, false);
                }
                if (resultado == CargoService.EstadoCreacion.Duplicado)
                {
                    ViewBag.ErrorCodigo = CargoDuplicado;
                    return MostrarFormulario(cargo, enCatalogo, false);
                }

                TempData["mensajeTemporal"] = $"El cargo {cargo.PecarCodigo} se creó correctamente.";
                return Redirect("~/cargos");
            }
            catch (Exception ex)
            {
                Trace.TraceError("No se pudo crear el cargo: {0}", ex);
                ViewBag.ErrorGeneral = "No fue posible guardar el cargo. Intente nuevamente en unos minutos.";
                return MostrarFormulario(cargo, enCatalogo, false);
            }
        }

        [HttpGet]
        [Route("cargos/editar")]
        public ActionResult Editar(string dep, string cargo)
        {
            string codigoDep = Normalizar(dep);
            string codigoCargo = Normalizar(cargo);
            if (!EsCodigoValido(codigoDep) || !EsCodigoValido(codigoCargo)) return HttpNotFound();

            try
            {
                var registro = cargoService.Buscar(codigoDep, codigoCargo);
                if (registro == null) return HttpNotFound();
                return MostrarFormulario(registro, false, true);
            }
            catch (Exception ex)
            {
                Trace.TraceError("No se pudo cargar el cargo para su edición: {0}", ex);
                TempData["errorTemporal"] = "No fue posible cargar el cargo. Intente nuevamente en unos minutos.";
                return Redirect("~/cargos");
            }
        }

        [HttpPost]
        [Route("cargos/editar")]
        [ValidateAntiForgeryToken]
        public ActionResult Editar(string PedepCodigo, string PecarCodigo, string PecarDescri, string desdeCatalogo)
        {
            var cargo = LeerCargo(PedepCodigo, PecarCodigo, PecarDescri);
            bool enCatalogo = "true".Equals(desdeCatalogo, StringComparison.OrdinalIgnoreCase);

            if (!Validar(cargo)) return MostrarFormulario(cargo, enCatalogo, true);

            try
            {
                if (!cargoService.Editar(cargo)) return HttpNotFound();
                TempData["mensajeTemporal"] = $"El cargo {cargo.PecarCodigo} se actualizó correctamente.";
                return Redirect("~/cargos");
            }
            catch (Exception ex)
            {
                Trace.TraceError("No se pudo actualizar el cargo: {0}", ex);
                ViewBag.ErrorGeneral = "No fue posible actualizar el cargo. Intente nuevamente en unos minutos.";
                return MostrarFormulario(cargo, enCatalogo, true);
            }
        }

        [HttpPost]
        [Route("cargos/eliminar")]
        [ValidateAntiForgeryToken]
        public ActionResult Eliminar(string dep, string cargo)
        {
            string codigoDep = Normalizar(dep);
            string codigoCargo = Normalizar(cargo);
            if (!EsCodigoValido(codigoDep) || !EsCodigoValido(codigoCargo))
            {
                TempData["errorTemporal"] = "Seleccione un cargo válido para eliminar.";
                return Redirect("~/cargos");
            }

            try
            {
                var resultado = cargoService.Eliminar(codigoDep, codigoCargo);
                switch (resultado)
                {
                    case CargoService.EstadoEliminacion.Eliminado:
                        TempData["mensajeTemporal"] = $"El cargo {codigoCargo} se eliminó correctamente.";
                        break;
                    case CargoService.EstadoEliminacion.NoExiste:
                        TempData["errorTemporal"] = "El cargo ya no existe.";
                        break;
                    case CargoService.EstadoEliminacion.TieneDependencias:
                        TempData["errorTemporal"] = "No se puede eliminar el cargo porque tiene personal asociado.";
                        break;
                }
            }
            catch (Exception ex)
            {
                Trace.TraceError("No se pudo eliminar el cargo: {0}", ex);
                TempData["errorTemporal"] = "No fue posible eliminar el cargo. Intente nuevamente en unos minutos.";
            }
            return Redirect("~/cargos");
        }

        private ActionResult MostrarCatalogo(PecarCargo cargo, bool editando)
        {
            ViewBag.Mensaje = TempData["mensajeTemporal"];
            ViewBag.Error = TempData["errorTemporal"];
            try
            {
                var modelo = new CargosIndexViewModel(
                    cargoService.Listar(),
                    cargoService.ListarDepartamentos(),
                    cargo,
                    editando);
                return View("Index", modelo);
            }
            catch (Exception ex)
            {
                Trace.TraceError("No se pudo consultar el catálogo de cargos: {0}", ex);
                ViewBag.ErrorCarga = "No fue posible cargar el catálogo de cargos. Intente nuevamente en unos minutos.";
                return View("Index", new CargosIndexViewModel(new List<PecarCargo>(), new List<PedepDepar>(), cargo, editando));
            }
        }

        private ActionResult MostrarFormulario(PecarCargo cargo, bool desdeCatalogo, bool editando)
        {
            if (desdeCatalogo) return MostrarCatalogo(cargo, editando);

            try
            {
                ViewBag.Departamentos = cargoService.ListarDepartamentos();
            }
            catch (Exception ex)
            {
                Trace.TraceError("No se pudo cargar la lista de departamentos: {0}", ex);
                ViewBag.ErrorGeneral = "No fue posible cargar los departamentos. Intente nuevamente en unos minutos.";
                ViewBag.Departamentos = new List<PedepDepar>();
            }
            return View(editando ? "Editar" : "Crear", cargo);
        }

        private static PecarCargo LeerCargo(string dep, string cargo, string descri) => new PecarCargo
        {
            PedepCodigo = Normalizar(dep),
            PecarCodigo = Normalizar(cargo),
            PecarDescri = Normalizar(descri)
        };

        private bool Validar(PecarCargo cargo)
        {
            bool valido = true;
            if (!EsCodigoValido(cargo.PedepCodigo))
            {
                ViewBag.ErrorDep = "Seleccione un departamento válido.";
                valido = false;
            }
            if (!EsCodigoValido(cargo.PecarCodigo))
            {
                ViewBag.ErrorCodigo = "Ingrese un código de cargo de 1 a 3 caracteres.";
                valido = false;
            }
            if (string.IsNullOrWhiteSpace(cargo.PecarDescri) || cargo.PecarDescri.Length > 50)
            {
                ViewBag.ErrorDescri = "Ingrese una descripción de 1 a 50 caracteres.";
                valido = false;
            }
            return valido;
        }

        private static bool EsCodigoValido(string codigo) => !string.IsNullOrEmpty(codigo) && codigo.Length <= 3;
        private static string Normalizar(string valor) => (valor ?? string.Empty).Trim().ToUpperInvariant();
    }
}
