namespace ApiEjemplo.Helpers
{
    // La pantalla del crédito manda el formulario completo aunque solo se haya corregido la
    // colonia. Estas reglas dicen qué cambió de verdad, para no recalcular lo demás.
    public static class EdicionPrestamoHelper
    {
        // La versión anterior de la pantalla mandaba las fechas en UTC y 12 h adelante de las
        // guardadas, aunque nadie las tocara. Puede seguir abierta en alguna pestaña.
        private const int HorasPantallaAnterior = 12;

        /// <summary>La fecha por guardar, o null si la recibida es la que ya estaba.</summary>
        public static DateTime? FechaNueva(DateTime? recibida, DateTime guardada)
        {
            if (recibida is not DateTime fecha) return null;

            // La pantalla anterior recorta los segundos; por eso no se compara exacto
            bool EsIgualA(DateTime otra) => (fecha - otra).Duration() < TimeSpan.FromMinutes(1);

            if (EsIgualA(guardada)) return null;
            if (fecha.Kind == DateTimeKind.Utc && EsIgualA(guardada.AddHours(HorasPantallaAnterior))) return null;

            return DateTime.SpecifyKind(fecha, DateTimeKind.Unspecified);
        }

        /// <summary>Texto por guardar: null conserva lo que había y vacío lo borra.</summary>
        public static string? TextoNuevo(string? recibido, string? guardado) =>
            recibido == null ? guardado
            : string.IsNullOrWhiteSpace(recibido) ? null
            : recibido.Trim();
    }
}
