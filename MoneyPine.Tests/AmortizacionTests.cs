using ApiEjemplo.Services;
using Xunit;

namespace MoneyPine.Tests;

/// <summary>
/// Pruebas del reparto de la tabla de amortización con pago fijo.
/// Regla de la financiera: todos los pagos iguales (incluido el último), el
/// capital absorbe el redondeo y en el último periodo el sobrante del pago se
/// reparte en interés + IVA, con el IVA siempre al 16% del interés.
/// </summary>
public class AmortizacionTests
{
    private const decimal IvaRate = 0.16m;

    // ── Caso del cliente: 8,000 a 25 pagos semanales ──────────────────────
    // capital 320.00 + interés 160.00 + IVA 25.60 = 505.60 => pago 506.00

    private static List<AmortizacionService.PeriodoCalculado> CasoCliente()
        => AmortizacionService.CalcularPeriodos(8_000m, 25, 506m, 160m, 25.60m, IvaRate);

    [Fact]
    public void PeriodosNormales_ElCapitalAbsorbeElRedondeo()
    {
        foreach (var p in CasoCliente().Take(24))
        {
            Assert.Equal(320.40m, p.AbonoCapital);
            Assert.Equal(160.00m, p.Interes);
            Assert.Equal(25.60m, p.Iva);
            Assert.Equal(506.00m, p.Pago);
        }
    }

    [Fact]
    public void UltimoPeriodo_MismoPago_ElSobranteVaAInteresEIva()
    {
        var ultimo = CasoCliente().Last();

        Assert.Equal(310.40m, ultimo.AbonoCapital);
        Assert.Equal(168.62m, ultimo.Interes);
        Assert.Equal(26.98m, ultimo.Iva);
        Assert.Equal(506.00m, ultimo.Pago);
        Assert.Equal(0m, ultimo.SaldoFinal);
    }

    [Fact]
    public void CasoCliente_Totales()
    {
        var periodos = CasoCliente();

        Assert.Equal(8_000.00m, periodos.Sum(p => p.AbonoCapital));
        Assert.Equal(4_008.62m, periodos.Sum(p => p.Interes));
        Assert.Equal(641.38m, periodos.Sum(p => p.Iva));
        Assert.Equal(12_650.00m, periodos.Sum(p => p.Pago)); // 506 x 25, igual que antes
    }

    [Fact]
    public void CapitalPendienteYSaldo_UsanElCapitalRealDeCadaPeriodo()
    {
        var periodos = CasoCliente();

        Assert.Equal(8_000.00m, periodos[0].CapitalPendiente);
        Assert.Equal(7_679.60m, periodos[0].SaldoFinal);
        Assert.Equal(7_679.60m, periodos[1].CapitalPendiente);
        Assert.Equal(310.40m, periodos[24].CapitalPendiente);
    }

    // ── Invariantes en distintos créditos ─────────────────────────────────
    // Entradas calculadas como en PrestamoController: capital = monto / plazo,
    // interés e IVA por periodo, pago = la suma redondeada hacia arriba al peso.

    public static IEnumerable<object[]> Creditos => new List<object[]>
    {
        new object[] { 8_000m,  25, 506m,  160m,    25.60m }, // semanal 8%
        new object[] { 10_000m, 12, 1414m, 500m,    80m    }, // mensual 5%: 833.33 + 500 + 80
        new object[] { 3_500m,  16, 290m,  61.25m,  9.80m  }, // semanal 7%: 218.75 + 61.25 + 9.80
        new object[] { 15_000m, 24, 1017m, 337.50m, 54m    }, // quincenal 4.5%: 625 + 337.50 + 54
        new object[] { 1_000m,  4,  308m,  50m,     8m     }, // pago exacto, sin redondeo
        new object[] { 1_000m,  52, 49m,   25m,     4m     }, // el capital se acaba antes del último
    };

    [Theory]
    [MemberData(nameof(Creditos))]
    public void Invariantes(decimal monto, int plazo, decimal pago, decimal interes, decimal iva)
    {
        var periodos = AmortizacionService.CalcularPeriodos(monto, plazo, pago, interes, iva, IvaRate);

        Assert.Equal(plazo, periodos.Count);
        // El capital cuadra exacto con lo prestado
        Assert.Equal(monto, periodos.Sum(p => p.AbonoCapital));
        // Todos los pagos iguales, incluido el último
        Assert.All(periodos, p => Assert.Equal(pago, p.Pago));
        // El IVA es el 16% del interés en cada periodo (al centavo)
        Assert.All(periodos, p => Assert.True(
            Math.Abs(p.Iva - p.Interes * IvaRate) <= 0.01m,
            $"Periodo {p.Periodo}: IVA {p.Iva} no es el 16% de {p.Interes}"));
        // Los saldos encadenan y terminan en cero
        Assert.All(periodos, p => Assert.Equal(p.CapitalPendiente - p.AbonoCapital, p.SaldoFinal));
        Assert.All(periodos, p => Assert.True(p.SaldoFinal >= 0m));
        Assert.Equal(0m, periodos.Last().SaldoFinal);
    }

    // ── Casos especiales ───────────────────────────────────────────────────

    [Fact]
    public void CapitalSeAcabaAntes_LosPeriodosRestantesSonSoloInteresEIva()
    {
        // 1,000 a 52 semanas: el capital de 20.00 (19.23 + redondeo) termina en el periodo 50
        var periodos = AmortizacionService.CalcularPeriodos(1_000m, 52, 49m, 25m, 4m, IvaRate);

        Assert.Equal(0m, periodos[49].SaldoFinal);
        Assert.All(periodos.Skip(50), p =>
        {
            Assert.Equal(0m, p.AbonoCapital);
            Assert.Equal(42.24m, p.Interes);
            Assert.Equal(6.76m, p.Iva);
        });
    }

    [Fact]
    public void SinIva_TodoElSobranteEsInteres()
    {
        // 8,000 a 25 semanas con interés 160.50 y sin IVA => pago 481
        var periodos = AmortizacionService.CalcularPeriodos(8_000m, 25, 481m, 160.50m, 0m, 0m);
        var ultimo = periodos.Last();

        Assert.All(periodos, p => Assert.Equal(0m, p.Iva));
        Assert.Equal(8_000m, periodos.Sum(p => p.AbonoCapital));
        Assert.Equal(308.00m, ultimo.AbonoCapital);
        Assert.Equal(173.00m, ultimo.Interes);
        Assert.Equal(481m, ultimo.Pago);
    }

    [Fact]
    public void SinInteres_ElUltimoPagoEsSoloElCapitalQueFalta()
    {
        // 1,000 a 3 pagos sin interés: 333.33 se redondea a 334
        var periodos = AmortizacionService.CalcularPeriodos(1_000m, 3, 334m, 0m, 0m, IvaRate);

        Assert.Equal(new[] { 334m, 334m, 332m }, periodos.Select(p => p.Pago));
        Assert.All(periodos, p => Assert.Equal(0m, p.Interes));
        Assert.Equal(1_000m, periodos.Sum(p => p.AbonoCapital));
    }
}
