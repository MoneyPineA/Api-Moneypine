using System;

namespace ApiEjemplo.Helpers
{
    public static class TimeHelper
    {
        private static readonly TimeZoneInfo MexicoZone =
            TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)");

        public static DateTime GetMexicoTime()
        {
            return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, MexicoZone);
        }

        public static DateTime ConvertToMexicoTime(DateTime utcDate)
        {
            return TimeZoneInfo.ConvertTimeFromUtc(utcDate, MexicoZone);
        }

        /// <summary>
        /// Fecha elegida en pantalla. Si llega sin zona horaria ("2027-01-05") ya es el día que
        /// se eligió: convertirla la dejaba a las 18:00 del día anterior. Solo se convierte la
        /// que llega en UTC ("2027-01-05T06:00:00Z").
        /// </summary>
        public static DateTime FechaElegida(DateTime fecha)
        {
            return fecha.Kind == DateTimeKind.Utc ? ConvertToMexicoTime(fecha) : fecha;
        }
    }
}