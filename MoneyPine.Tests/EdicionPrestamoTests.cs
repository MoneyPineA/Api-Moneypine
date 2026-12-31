using System.Text.Json;
using ApiEjemplo.DTOs.Prestamo;
using ApiEjemplo.Helpers;
using Xunit;

namespace MoneyPine.Tests;

/// <summary>
/// Pruebas de qué se considera un cambio al guardar un crédito desde su pantalla, y de que
/// la fecha elegida al abrirlo se guarda ese mismo día. Las fechas pasan por JSON porque de
/// ahí depende si llegan como hora local o como UTC.
/// </summary>
public class EdicionPrestamoTests
{
    private static DateTime? Recibir(string? texto) =>
        JsonSerializer.Deserialize<PrestamoUpdateDTO>(
            JsonSerializer.Serialize(new { fecha_inicio = texto }))!.fecha_inicio;

    private static DateTime Guardada(string texto) => DateTime.Parse(texto);

    // ── Guardar sin tocar la fecha no la mueve ─────────────────────────────

    [Theory]
    // guardada en BD,            lo que manda la pantalla
    [InlineData("2027-01-05T00:00:00",        "2027-01-05T00:00:00")]         // pantalla actual
    [InlineData("2026-12-31T16:20:19.254502", "2026-12-31T16:20:19.254502")]  // con segundos y fracciones
    [InlineData("2027-01-04T18:00:00",        "2027-01-05T06:00:00.000Z")]    // pantalla anterior: UTC y 12 h adelante
    [InlineData("2027-01-05T00:00:00",        "2027-01-05T12:00:00.000Z")]
    [InlineData("2026-12-31T16:20:59.999999", "2027-01-01T04:20:00.000Z")]    // la anterior recorta los segundos
    [InlineData("2027-01-05T00:00:00",        null)]                          // no se manda
    public void FechaSinTocar(string guardada, string? recibida) =>
        Assert.Null(EdicionPrestamoHelper.FechaNueva(Recibir(recibida), Guardada(guardada)));

    [Fact]
    public void GuardarMuchasVecesNoLaRecorre()
    {
        var fecha = Guardada("2026-12-31T16:20:19");
        for (int i = 0; i < 10; i++)
        {
            // Lo que haría la pantalla anterior: mostrarla en UTC y volverla a convertir
            var enviada = fecha.AddHours(12).ToString("yyyy-MM-ddTHH:mm:00.000Z");
            fecha = EdicionPrestamoHelper.FechaNueva(Recibir(enviada), fecha) ?? fecha;
        }
        Assert.Equal(Guardada("2026-12-31T16:20:19"), fecha);
    }

    // ── Un cambio de verdad sí se guarda, en el día elegido ────────────────

    [Theory]
    [InlineData("2027-01-04T18:00:00", "2027-01-05T00:00:00",      "2027-01-05")]  // corregir el día recorrido
    [InlineData("2027-01-05T00:00:00", "2027-01-06T00:00:00",      "2027-01-06")]  // un día después
    [InlineData("2027-01-05T00:00:00", "2027-01-04T00:00:00",      "2027-01-04")]  // un día antes
    [InlineData("2027-01-05T00:00:00", "2027-01-05T12:00:00",      "2027-01-05")]  // las 12 h solo se perdonan en UTC
    [InlineData("2027-01-05T00:00:00", "2027-01-08T12:00:00.000Z", "2027-01-08")]  // cambio hecho en la pantalla anterior
    [InlineData("2027-01-05T00:00:00", "2027-01-04T12:00:00.000Z", "2027-01-04")]
    [InlineData("2026-12-31T16:20:19", "2026-12-20T00:00:00.000Z", "2026-12-20")]  // "Fecha creada" en la anterior
    public void FechaCambiada(string guardada, string recibida, string dia)
    {
        var nueva = EdicionPrestamoHelper.FechaNueva(Recibir(recibida), Guardada(guardada));
        Assert.Equal(dia, nueva?.ToString("yyyy-MM-dd"));
        Assert.Equal(DateTimeKind.Unspecified, nueva!.Value.Kind);
    }

    // ── Datos opcionales ───────────────────────────────────────────────────

    [Theory]
    [InlineData(null,       "BANCO X", "BANCO X")]  // no se tocó
    [InlineData("",         "BANCO X", null)]       // se borró
    [InlineData("  ",       "BANCO X", null)]
    [InlineData(" BANCO Y ", "BANCO X", "BANCO Y")]
    [InlineData(null,       null,      null)]
    public void TextoOpcional(string? recibido, string? guardado, string? espera) =>
        Assert.Equal(espera, EdicionPrestamoHelper.TextoNuevo(recibido, guardado));

    // ── Apertura: el primer pago cae el día elegido ────────────────────────

    [Theory]
    [InlineData("2027-01-05",               "2027-01-05T00:00:00")]  // la pantalla de apertura; antes quedaba el 4 a las 18:00
    [InlineData("2027-01-05T00:00:00",      "2027-01-05T00:00:00")]
    [InlineData("2027-01-05T06:00:00.000Z", "2027-01-05T00:00:00")]  // medianoche de México en UTC
    public void FechaElegidaAlAbrir(string recibida, string espera) =>
        Assert.Equal(DateTime.Parse(espera), TimeHelper.FechaElegida(Recibir(recibida)!.Value));
}
