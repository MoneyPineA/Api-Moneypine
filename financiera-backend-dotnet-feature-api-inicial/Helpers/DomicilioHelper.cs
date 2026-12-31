using System.Text;
using System.Text.RegularExpressions;

namespace ApiEjemplo.Helpers
{
    // El domicilio del cliente está guardado dos veces: "direccion" (calle y números en un
    // solo texto, "TLAXCALA #77 Int.3") y las columnas calle / num_ext / numero_int.
    //
    // Manda "direccion": es la completa y la que siempre usaron contratos y buró. Las
    // columnas separadas solo la respaldan cuando falta. Aquí se decide cuál es el domicilio
    // para que pantallas y documentos muestren el mismo. Solo lee: no modifica datos.
    public static class DomicilioHelper
    {
        // En minúsculas como los demás DTO: así llegan al frontend.
        // alterno = las columnas separadas dicen OTRO domicilio; el personal debe elegir.
        public record Domicilio(string calle, string num_ext, string numero_int, string texto, Domicilio? alterno = null);

        // El número exterior se limita a 12 caracteres ("MANZANA 24") para no confundirlo con
        // texto libre como "TLAXCALA #77 ENTRE PUEBLA Y OAXACA"
        private static readonly Regex Formato = new(
            @"^(?<calle>[^#]+?)(?: #(?<ext>[^#]{1,12}?))?(?: Int\.(?<int>[^#]{1,20}))?$",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

        /// <summary>"TLAXCALA", "77", "3" => "TLAXCALA #77 Int.3" (mismo formato que arma el alta).</summary>
        public static string Unir(string? calle, string? numExt, string? numInt)
        {
            string c = Limpio(calle), e = Limpio(numExt), i = Limpio(numInt);
            return string.Join(" ", new[] { c, e == "" ? "" : $"#{e}", i == "" ? "" : $"Int.{i}" }.Where(p => p != ""));
        }

        public static Domicilio Resolver(string? direccion, string? calle, string? numExt, string? numInt)
        {
            string d = Limpio(direccion), c = Limpio(calle), e = Limpio(numExt), i = Limpio(numInt);

            // Guardado con las pantallas actuales: las columnas son exactamente la dirección
            if (d == Unir(c, e, i)) return new Domicilio(c, e, i, d);

            var columnas = Armar(SinNumero(c, e), e, i);
            if (d == "") return columnas;

            var propio = Separar(d);
            if (!EsElMismo(d, propio, c, columnas))
                return propio with { alterno = columnas };

            // La dirección trae solo la calle y el número quedó en su columna
            var sinNumeros = propio.num_ext == "" && propio.numero_int == "";
            return sinNumeros && (e != "" || i != "")
                ? Armar(SinNumero(propio.calle, e), e, i)
                : propio;
        }

        private static Domicilio Armar(string calle, string ext, string interior)
            => new(calle, ext, interior, Unir(calle, ext, interior));

        private static Domicilio Separar(string texto)
        {
            var m = Formato.Match(texto);
            if (m.Success)
            {
                var partes = Armar(m.Groups["calle"].Value, m.Groups["ext"].Value, m.Groups["int"].Value);
                // Solo vale si al volver a unirlo queda idéntico; si no, se deja completo en calle
                if (partes.texto == texto) return partes;
            }
            return new Domicilio(texto, "", "", texto);
        }

        private static bool EsElMismo(string direccion, Domicilio propio, string calle, Domicilio columnas)
        {
            if (Clave(direccion) == Clave(columnas.texto)) return true;

            var mismaCalle = calle == ""
                || Clave(propio.calle) == Clave(columnas.calle)
                || Clave(propio.calle) == Clave(calle);
            if (!mismaCalle) return false;

            static bool Compatible(string columna, string enDireccion) => columna == "" || Clave(columna) == Clave(enDireccion);

            return (propio.num_ext == "" && propio.numero_int == "")
                || (Compatible(columnas.num_ext, propio.num_ext) && Compatible(columnas.numero_int, propio.numero_int));
        }

        // En los clientes migrados, calle suele traer pegado el número exterior: "TEZONTLE 160"
        private static string SinNumero(string calle, string ext)
            => ext != "" && calle.EndsWith(" " + ext, StringComparison.OrdinalIgnoreCase)
                ? calle[..^(ext.Length + 1)].TrimEnd(' ', '#')
                : calle;

        private static string Limpio(string? s) => Regex.Replace(s ?? "", @"\s+", " ").Trim();

        // Para comparar sin que importen mayúsculas, acentos, espacios ni signos
        private static string Clave(string s)
        {
            var clave = new StringBuilder();
            foreach (var ch in s.Normalize(NormalizationForm.FormD))
                if (char.IsLetterOrDigit(ch)) clave.Append(char.ToUpperInvariant(ch));
            return clave.ToString();
        }
    }
}
