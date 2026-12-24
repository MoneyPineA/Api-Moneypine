namespace ApiEjemplo.Services
{
    /// <summary>
    /// Reparto capital / interés / IVA de la tabla de amortización.
    ///
    /// Regla de la financiera: todos los pagos son iguales, incluido el último,
    /// y valen la parcialidad redondeada hacia arriba al peso (pago_mes).
    ///
    ///   - Periodos normales: el interés y el IVA van exactos y el capital
    ///     absorbe el redondeo de la parcialidad.
    ///       Ej. 8,000 a 25 semanas: 320.40 + 160.00 + 25.60 = 506.00
    ///
    ///   - Último periodo (o antes, si el capital pendiente ya no alcanza):
    ///     el capital es lo que falta por pagar y el resto del pago se reparte
    ///     en interés + IVA, para que el capital sume exactamente el monto y el
    ///     IVA siga siendo la tasa sobre el interés.
    ///       Ej. periodo 25: 310.40 + 168.62 + 26.98 = 506.00
    ///
    ///   - Crédito sin interés: no hay dónde acomodar el sobrante, así que el
    ///     último pago es solo el capital que falta.
    ///
    /// La lógica es estática y pura (sin BD) para poder probarla con tests
    /// unitarios; el controlador pone las fechas y persiste.
    /// </summary>
    public static class AmortizacionService
    {
        public record PeriodoCalculado(
            int     Periodo,
            decimal CapitalPendiente,
            decimal AbonoCapital,
            decimal Interes,
            decimal Iva,
            decimal Pago,
            decimal SaldoFinal);

        /// <param name="pagoRegular">Parcialidad ya redondeada (pago_mes del préstamo).</param>
        /// <param name="interesPorPago">Interés normal de un periodo, redondeado a centavos.</param>
        /// <param name="ivaPorPago">IVA de un periodo, redondeado a centavos.</param>
        /// <param name="ivaRate">Tasa de IVA como fracción (0.16), o 0 si el crédito no lleva IVA.</param>
        public static List<PeriodoCalculado> CalcularPeriodos(
            decimal monto,
            int     plazo,
            decimal pagoRegular,
            decimal interesPorPago,
            decimal ivaPorPago,
            decimal ivaRate)
        {
            var periodos = new List<PeriodoCalculado>();
            decimal capitalRestante = monto;

            for (int i = 1; i <= plazo; i++)
            {
                decimal capital = pagoRegular - interesPorPago - ivaPorPago;
                decimal interes = interesPorPago;
                decimal iva     = ivaPorPago;
                decimal pago    = pagoRegular;

                if (i == plazo || capital >= capitalRestante)
                {
                    capital = capitalRestante;
                    if (interesPorPago > 0)
                    {
                        decimal resto = pagoRegular - capital;
                        interes = Math.Round(resto / (1m + ivaRate), 2);
                        iva     = resto - interes;
                    }
                    else
                    {
                        interes = 0m;
                        iva     = 0m;
                        pago    = capital;
                    }
                }

                periodos.Add(new PeriodoCalculado(
                    i, capitalRestante, capital, interes, iva, pago, capitalRestante - capital));
                capitalRestante -= capital;
            }

            return periodos;
        }
    }
}
