using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using SIGH_DOTNET_SQL_GR06.Data;
using SIGH_DOTNET_SQL_GR06.Models.Entities;

namespace SIGH_DOTNET_SQL_GR06.Services
{
    public class CargoService
    {
        public enum EstadoCreacion { Correcto, DepartamentoNoExiste, Duplicado }
        public enum EstadoEliminacion { Eliminado, NoExiste, TieneDependencias }

        public List<PecarCargo> Listar()
        {
            using (var db = new SighDbContext())
            {
                return db.Cargos
                    .AsNoTracking()
                    .Include(c => c.PedepCodigoNavigation)
                    .OrderBy(c => c.PedepCodigo)
                    .ThenBy(c => c.PecarCodigo)
                    .ToList()
                    .Select(NormalizarEntidad)
                    .ToList();
            }
        }

        public PecarCargo Buscar(string pedepCodigo, string pecarCodigo)
        {
            using (var db = new SighDbContext())
            {
                var cargo = db.Cargos
                    .AsNoTracking()
                    .Include(c => c.PedepCodigoNavigation)
                    .FirstOrDefault(c => c.PedepCodigo == pedepCodigo && c.PecarCodigo == pecarCodigo);
                return cargo == null ? null : NormalizarEntidad(cargo);
            }
        }

        public List<PedepDepar> ListarDepartamentos()
        {
            using (var db = new SighDbContext())
            {
                return db.Departamentos
                    .AsNoTracking()
                    .OrderBy(d => d.PedepCodigo)
                    .ToList()
                    .Select(DepartamentoService.NormalizarEntidad)
                    .ToList();
            }
        }

        public EstadoCreacion Crear(PecarCargo cargo)
        {
            using (var db = new SighDbContext())
            {
                if (!db.Departamentos.Any(d => d.PedepCodigo == cargo.PedepCodigo))
                {
                    return EstadoCreacion.DepartamentoNoExiste;
                }

                if (db.Cargos.Any(c => c.PedepCodigo == cargo.PedepCodigo && c.PecarCodigo == cargo.PecarCodigo))
                {
                    return EstadoCreacion.Duplicado;
                }

                try
                {
                    db.Cargos.Add(new PecarCargo
                    {
                        PedepCodigo = cargo.PedepCodigo,
                        PecarCodigo = cargo.PecarCodigo,
                        PecarDescri = cargo.PecarDescri
                    });
                    db.SaveChanges();
                    return EstadoCreacion.Correcto;
                }
                catch (DbUpdateException ex) when (SqlErrorHelper.EsDuplicado(ex))
                {
                    return EstadoCreacion.Duplicado;
                }
                catch (DbUpdateException ex) when (SqlErrorHelper.EsRestriccionFk(ex))
                {
                    return EstadoCreacion.DepartamentoNoExiste;
                }
            }
        }

        public bool Editar(PecarCargo cargo)
        {
            using (var db = new SighDbContext())
            {
                var actual = db.Cargos.FirstOrDefault(c => c.PedepCodigo == cargo.PedepCodigo && c.PecarCodigo == cargo.PecarCodigo);
                if (actual == null) return false;

                actual.PecarDescri = cargo.PecarDescri;
                db.SaveChanges();
                return true;
            }
        }

        public EstadoEliminacion Eliminar(string pedepCodigo, string pecarCodigo)
        {
            using (var db = new SighDbContext())
            {
                var actual = db.Cargos.FirstOrDefault(c => c.PedepCodigo == pedepCodigo && c.PecarCodigo == pecarCodigo);
                if (actual == null) return EstadoEliminacion.NoExiste;

                try
                {
                    db.Cargos.Remove(actual);
                    db.SaveChanges();
                    return EstadoEliminacion.Eliminado;
                }
                catch (DbUpdateException ex) when (SqlErrorHelper.EsRestriccionFk(ex))
                {
                    return EstadoEliminacion.TieneDependencias;
                }
            }
        }

        private static PecarCargo NormalizarEntidad(PecarCargo c) => new PecarCargo
        {
            PedepCodigo = (c.PedepCodigo ?? string.Empty).Trim(),
            PecarCodigo = (c.PecarCodigo ?? string.Empty).Trim(),
            PecarDescri = (c.PecarDescri ?? string.Empty).Trim(),
            PedepCodigoNavigation = c.PedepCodigoNavigation == null
                ? null
                : DepartamentoService.NormalizarEntidad(c.PedepCodigoNavigation)
        };
    }
}
