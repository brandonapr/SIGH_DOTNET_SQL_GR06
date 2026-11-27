using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Text.RegularExpressions;
using SIGH_DOTNET_SQL_GR06.Data;
using SIGH_DOTNET_SQL_GR06.Models.Entities;

namespace SIGH_DOTNET_SQL_GR06.Services
{
    public class PersonaService
    {
        public enum Resultado { Correcto, NoExiste, EmailDuplicado, DepartamentoInvalido, EnUso, SinCodigos, Conflicto }

        public List<PeperPerson> Listar()
        {
            using (var db = new SighDbContext())
            {
                return db.Personas
                    .AsNoTracking()
                    .Include(p => p.PedepCodigoNavigation)
                    .OrderBy(p => p.PeperCodigo)
                    .ToList()
                    .Select(NormalizarEntidad)
                    .ToList();
            }
        }

        // Genera códigos correlativos P00001..P99999 a partir del máximo existente.
        public static string SiguienteCodigo(IEnumerable<string> codigos)
        {
            int maximo = 0;
            foreach (string codigo in codigos)
            {
                string valor = (codigo ?? string.Empty).Trim().ToUpperInvariant();
                if (Regex.IsMatch(valor, @"^P[0-9]{5}$") && int.TryParse(valor.Substring(1), out int numero))
                {
                    maximo = Math.Max(maximo, numero);
                }
            }
            return maximo >= 99999 ? string.Empty : $"P{maximo + 1:D5}";
        }

        public Resultado Guardar(PeperPerson datos, string departamento, bool nuevo)
        {
            using (var db = new SighDbContext())
            using (var tx = db.Database.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    PeperPerson actual = nuevo
                        ? new PeperPerson()
                        : db.Personas.FirstOrDefault(p => p.PeperCodigo == datos.PeperCodigo);

                    if (actual == null)
                    {
                        tx.Rollback();
                        return Resultado.NoExiste;
                    }

                    string depCodigo = string.IsNullOrEmpty(departamento) ? null : departamento;
                    if (depCodigo != null && !db.Departamentos.Any(d => d.PedepCodigo == depCodigo))
                    {
                        tx.Rollback();
                        return Resultado.DepartamentoInvalido;
                    }

                    string emailLower = (datos.PeperEmail ?? string.Empty).Trim().ToLowerInvariant();
                    string codigoComparacion = nuevo ? string.Empty : datos.PeperCodigo;
                    bool emailRepetido = db.Personas.Any(p =>
                        p.PeperEmail.ToLower() == emailLower && p.PeperCodigo != codigoComparacion);

                    if (emailRepetido)
                    {
                        tx.Rollback();
                        return Resultado.EmailDuplicado;
                    }

                    if (nuevo)
                    {
                        string codigo = SiguienteCodigo(db.Personas.Select(p => p.PeperCodigo).ToList());
                        if (string.IsNullOrEmpty(codigo))
                        {
                            tx.Rollback();
                            return Resultado.SinCodigos;
                        }
                        actual.PeperCodigo = codigo;
                    }

                    actual.PeperApelli = datos.PeperApelli;
                    actual.PeperNombre = datos.PeperNombre;
                    actual.PeperEmail = datos.PeperEmail;
                    actual.PedepCodigo = depCodigo;

                    if (nuevo) db.Personas.Add(actual);
                    db.SaveChanges();
                    tx.Commit();
                    return Resultado.Correcto;
                }
                catch (DbUpdateException ex) when (SqlErrorHelper.EsRestriccion(ex))
                {
                    tx.Rollback();
                    return Resultado.Conflicto;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        public Resultado Eliminar(string codigo)
        {
            using (var db = new SighDbContext())
            using (var tx = db.Database.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    var actual = db.Personas.FirstOrDefault(p => p.PeperCodigo == codigo);
                    if (actual == null)
                    {
                        tx.Rollback();
                        return Resultado.NoExiste;
                    }

                    if (db.Usuarios.Any(u => u.PeperCodigo == codigo))
                    {
                        tx.Rollback();
                        return Resultado.EnUso;
                    }

                    db.Personas.Remove(actual);
                    db.SaveChanges();
                    tx.Commit();
                    return Resultado.Correcto;
                }
                catch (DbUpdateException ex) when (SqlErrorHelper.EsRestriccionFk(ex))
                {
                    tx.Rollback();
                    return Resultado.EnUso;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        private static PeperPerson NormalizarEntidad(PeperPerson p) => new PeperPerson
        {
            PeperCodigo = (p.PeperCodigo ?? string.Empty).Trim(),
            PedepCodigo = string.IsNullOrWhiteSpace(p.PedepCodigo) ? null : p.PedepCodigo.Trim(),
            PeperApelli = (p.PeperApelli ?? string.Empty).Trim(),
            PeperNombre = (p.PeperNombre ?? string.Empty).Trim(),
            PeperEmail = (p.PeperEmail ?? string.Empty).Trim(),
            PedepCodigoNavigation = p.PedepCodigoNavigation == null
                ? null
                : DepartamentoService.NormalizarEntidad(p.PedepCodigoNavigation)
        };
    }
}
