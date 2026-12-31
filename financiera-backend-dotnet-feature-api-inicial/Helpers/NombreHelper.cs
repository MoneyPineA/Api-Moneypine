namespace ApiEjemplo.Helpers
{
    public static class NombreHelper
    {
        // MONEYPINE-FIX: construye nombre del cliente sin duplicar apellido materno en clientes legacy
        // donde Usuario.nombre ya puede contener el nombre completo (ej. "ROBERTO CHAVEZ ROJAS")
        public static string BuildNombreCliente(string? nombre, string? apellido, string? apellidoMaterno, int clienteId)
        {
            var nombreBase = $"{nombre ?? ""} {apellido ?? ""}".Trim();
            var apMat      = (apellidoMaterno ?? "").Trim();

            string nombreFinal;
            if (string.IsNullOrWhiteSpace(apMat))
                nombreFinal = nombreBase;
            else if (nombreBase.ToUpper().EndsWith(apMat.ToUpper()))
                nombreFinal = nombreBase;           // apellido_materno ya está incluido
            else
                nombreFinal = $"{nombreBase} {apMat}".Trim();

            return string.IsNullOrWhiteSpace(nombreFinal) ? $"Cliente #{clienteId}" : nombreFinal;
        }

        // MONEYPINE-FIX: al corregir los apellidos en la ficha solo cambiaba la tabla cliente,
        // y contratos, pagos y cobranza (que leen usuario.apellido) seguían con el anterior.
        // usuario.apellido trae "PATERNO" (alta) o "PATERNO MATERNO" (migrados): se conserva
        // el estilo que tenga y, si no coincide con ninguno de los dos, no se toca.
        public static string SincronizarApellido(
            string? apellidoUsuario,
            string? paternoAntes, string? maternoAntes,
            string? paterno, string? materno)
        {
            static string L(string? s) => (s ?? "").Trim();
            static bool Igual(string a, string b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);

            var actual = L(apellidoUsuario);
            var pat    = L(paterno);
            var mat    = L(materno);
            var matAnt = L(maternoAntes);
            // Sin paterno propio, la ficha mostraba el de usuario: ese es el "anterior"
            var patAnt = L(paternoAntes) == "" ? actual : L(paternoAntes);

            var sinCambios = Igual(pat, patAnt) && Igual(mat, matAnt);
            // Vacío = migrado con el nombre completo en usuario.nombre: agregarlo lo duplicaría
            if (actual == "" || pat == "" || sinCambios) return apellidoUsuario ?? "";

            var traeAmbos  = matAnt != "" && actual.EndsWith(" " + matAnt, StringComparison.OrdinalIgnoreCase);
            var reconocido = actual == "-" || Igual(actual, patAnt) || Igual(actual, $"{patAnt} {matAnt}".Trim());
            if (!reconocido) return apellidoUsuario ?? "";

            return traeAmbos && mat != "" && !pat.EndsWith(" " + mat, StringComparison.OrdinalIgnoreCase)
                ? $"{pat} {mat}"
                : pat;
        }
    }
}
