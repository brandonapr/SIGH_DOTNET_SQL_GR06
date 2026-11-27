using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Infrastructure;
using System.Linq;
using SIGH_DOTNET_SQL_GR06.Data;
using SIGH_DOTNET_SQL_GR06.Models.Entities;

namespace SIGH_DOTNET_SQL_GR06.Services
{
    public class DepartamentoService
    {
        public enum EstadoCreacion { Correcto, Duplicado }
        public enum EstadoEdicion { Correcto, NoExiste, Modificado }
        public enum EstadoEliminacion { Eliminado, NoExiste, TieneDependencias }

        public List<PedepDepar> Listar()
        {
            using (var db = new SighDbContext())
            {
                return db.Departamentos
                    .AsNoTracking()
                    .OrderBy(d => d.PedepCodigo)
                    .ToList()
                    .Select(NormalizarEntidad)
                    .ToList();
            }
        }

        public PedepDepar Buscar(string codigo)
        {
            using (var db = new SighDbContext())
            {
                var depto = db.Departamentos.AsNoTracking().FirstOrDefault(d => d.PedepCodigo == codigo);
                return depto == null ? null : NormalizarEntidad(depto);
            }
        }

        public EstadoCreacion Crear(PedepDepar departamento)
        {
            using (var db = new SighDbContext())
            {
                if (db.Departamentos.Any(d => d.PedepCodigo == departamento.PedepCodigo))
                {
                    return EstadoCreacion.Duplicado;
                }

                try
                {
                    db.Departamentos.Add(new PedepDepar
                    {
                        PedepCodigo = departamento.PedepCodigo,
                        PedepDescri = departamento.PedepDescri
                    });
                    db.SaveChanges();
                    return EstadoCreacion.Correcto;
                }
                catch (DbUpdateException ex) when (SqlErrorHelper.EsDuplicado(ex))
                {
                    return EstadoCreacion.Duplicado;
                }
            }
        }

        public EstadoEdicion Editar(PedepDepar actualizado, string descripcionOriginal)
        {
            using (var db = new SighDbContext())
            using (var tx = db.Database.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    var actual = db.Departamentos.FirstOrDefault(d => d.PedepCodigo == actualizado.PedepCodigo);
                    if (actual == null)
                    {
                        tx.Commit();
                        return EstadoEdicion.NoExiste;
                    }

                    // Verifica concurrencia comparando contra la descripción firmada al abrir la vista.
                    if (!string.Equals(actual.PedepDescri?.Trim(), descripcionOriginal?.Trim(), StringComparison.Ordinal))
                    {
                        tx.Commit();
                        return EstadoEdicion.Modificado;
                    }

                    actual.PedepDescri = actualizado.PedepDescri;
                    db.SaveChanges();
                    tx.Commit();
                    return EstadoEdicion.Correcto;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        public EstadoEliminacion Eliminar(string codigo)
        {
            using (var db = new SighDbContext())
            using (var tx = db.Database.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    var actual = db.Departamentos.FirstOrDefault(d => d.PedepCodigo == codigo);
                    if (actual == null)
                    {
                        tx.Commit();
                        return EstadoEliminacion.NoExiste;
                    }

                    bool tieneDependencias = db.Personas.Any(p => p.PedepCodigo == codigo)
                                          || db.Cargos.Any(c => c.PedepCodigo == codigo);
                    if (tieneDependencias)
                    {
                        tx.Commit();
                        return EstadoEliminacion.TieneDependencias;
                    }

                    db.Departamentos.Remove(actual);
                    db.SaveChanges();
                    tx.Commit();
                    return EstadoEliminacion.Eliminado;
                }
                catch (DbUpdateException ex) when (SqlErrorHelper.EsRestriccionFk(ex))
                {
                    tx.Rollback();
                    return EstadoEliminacion.TieneDependencias;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        internal static PedepDepar NormalizarEntidad(PedepDepar d) => new PedepDepar
        {
            PedepCodigo = (d.PedepCodigo ?? string.Empty).Trim(),
            PedepDescri = (d.PedepDescri ?? string.Empty).Trim()
        };
    }
}
