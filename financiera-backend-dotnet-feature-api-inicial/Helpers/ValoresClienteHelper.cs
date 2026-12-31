namespace ApiEjemplo.Helpers
{
    // MONEYPINE-FIX: un solo texto por valor para sexo, estado civil y tipo de cliente.
    // El alta anterior guardaba "Femenino", "Soltero" o "TitularFisica"; la edición y el
    // reporte de buró solo reconocen los textos de la derecha, así que el dato existía
    // pero se veía como "-Elige-". Se traduce aquí y no en la pantalla porque una pestaña
    // abierta desde antes de un despliegue sigue mandando los textos viejos.
    // Lo que no esté en la tabla se guarda tal como llegó.
    public static class ValoresClienteHelper
    {
        private static readonly Dictionary<string, string> Sexos = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Masculino"] = "HOMBRE",
            ["Femenino"]  = "MUJER",
        };

        private static readonly Dictionary<string, string> EstadosCiviles = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Soltero"]     = "SOLTERO(A)",
            ["Casado"]      = "CASADO(A)",
            ["Divorciado"]  = "DIVORCIADO(A)",
            ["Viudo"]       = "VIUDO(A)",
            ["Unión libre"] = "UNION LIBRE",
            ["Concubinato"] = "CONCUBINATO",
        };

        private static readonly Dictionary<string, string> TiposCliente = new(StringComparer.OrdinalIgnoreCase)
        {
            ["TitularFisica"] = "Titular fisica (persona fisica)",
            ["TitularMoral"]  = "Titular moral (persona moral)",
        };

        public static string? Sexo(string? valor)        => Traducir(Sexos, valor);
        public static string? EstadoCivil(string? valor) => Traducir(EstadosCiviles, valor);
        public static string? TipoCliente(string? valor) => Traducir(TiposCliente, valor);

        private static string? Traducir(Dictionary<string, string> tabla, string? valor)
            => valor != null && tabla.TryGetValue(valor.Trim(), out var canonico) ? canonico : valor;
    }
}
