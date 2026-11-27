using System;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace SIGH_DOTNET_SQL_GR06.Security
{
    public static class SeguridadFormulario
    {
        private const string ClaveSesion = "llaveFormulario";

        private static byte[] ObtenerLlave(HttpSessionStateBase sesion)
        {
            var llave = sesion[ClaveSesion] as byte[];
            if (llave != null) return llave;

            llave = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(llave);
            }
            sesion[ClaveSesion] = llave;
            return llave;
        }

        private static string Firmar(HttpSessionStateBase sesion, string texto)
        {
            using (var hmac = new HMACSHA256(ObtenerLlave(sesion)))
            {
                var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(texto));
                return Convert.ToBase64String(hash).TrimEnd('=').Replace('+', '-').Replace('/', '_');
            }
        }

        public static bool TiempoConstante(string a, string b)
        {
            var bytesA = Encoding.UTF8.GetBytes(a ?? string.Empty);
            var bytesB = Encoding.UTF8.GetBytes(b ?? string.Empty);
            int diff = bytesA.Length ^ bytesB.Length;
            int len = Math.Min(bytesA.Length, bytesB.Length);
            for (int i = 0; i < len; i++)
            {
                diff |= bytesA[i] ^ bytesB[i];
            }
            return diff == 0;
        }

        // Firma la descripción original para detectar modificaciones concurrentes en edición.
        public static string Version(HttpSessionStateBase sesion, string codigo, string descripcion)
        {
            var raw = Encoding.UTF8.GetBytes(descripcion ?? string.Empty);
            var datos = Convert.ToBase64String(raw).TrimEnd('=').Replace('+', '-').Replace('/', '_');
            return datos + "." + Firmar(sesion, codigo + ":" + datos);
        }

        public static string LeerDescripcion(HttpSessionStateBase sesion, string codigo, string version)
        {
            if (sesion == null || string.IsNullOrEmpty(version) || version.Length > 400) return null;
            int sep = version.LastIndexOf('.');
            if (sep <= 0) return null;

            string datos = version.Substring(0, sep);
            string firma = version.Substring(sep + 1);
            if (!TiempoConstante(Firmar(sesion, codigo + ":" + datos), firma)) return null;

            try
            {
                string padded = datos.Replace('-', '+').Replace('_', '/');
                int mod = padded.Length % 4;
                if (mod > 0) padded += new string('=', 4 - mod);
                return Encoding.UTF8.GetString(Convert.FromBase64String(padded));
            }
            catch (FormatException)
            {
                return null;
            }
        }
    }
}
