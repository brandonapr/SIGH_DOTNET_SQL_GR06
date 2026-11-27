using System;
using System.Data.SqlClient;
using System.Linq;

namespace SIGH_DOTNET_SQL_GR06.Services
{
    internal static class SqlErrorHelper
    {
        public static bool TieneCodigo(Exception ex, params int[] codigos)
        {
            for (Exception actual = ex; actual != null; actual = actual.InnerException)
            {
                if (actual is SqlException sqlEx && codigos.Contains(sqlEx.Number))
                {
                    return true;
                }
            }
            return false;
        }

        public static bool EsDuplicado(Exception ex) => TieneCodigo(ex, 2627, 2601);

        public static bool EsRestriccionFk(Exception ex) => TieneCodigo(ex, 547);

        public static bool EsRestriccion(Exception ex) => TieneCodigo(ex, 547, 2627, 2601);
    }
}
