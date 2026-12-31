using ApiEjemplo.Helpers;
using Xunit;

namespace MoneyPine.Tests;

/// <summary>
/// Pruebas de qué domicilio se muestra cuando está guardado en "direccion" y en
/// calle / num_ext / numero_int. Los formatos son los que existen en producción;
/// las calles son inventadas.
/// </summary>
public class DomicilioHelperTests
{
    // ── Mismo domicilio en los dos lados, escrito de distinta forma ────────

    [Theory]
    // direccion, calle, num_ext, numero_int  =>  calle, exterior, interior
    [InlineData("NOGAL #77 Int.3",        "NOGAL",           "77",       "3",     "NOGAL",       "77",       "3")]    // alta actual
    [InlineData("NOGAL #160",             "NOGAL 160",       "160",      null,    "NOGAL",       "160",      "")]     // migrado: número pegado a la calle
    [InlineData("Nogal  #160 Int.B",      "NOGAL 160",       "160",      "B",     "Nogal",       "160",      "B")]    // minúsculas y doble espacio
    [InlineData("NOGAL #MZA 5 Int.LT 10", "NOGAL MZA 5",     "MZA 5",    "LT 10", "NOGAL",       "MZA 5",    "LT 10")]
    [InlineData("NOGAL  Int.26",          "NOGAL ",          "",         "26",    "NOGAL",       "",         "26")]   // sin número exterior
    [InlineData("CALLE 5 #5",             "CALLE 5 5",       "5",        null,    "CALLE 5",     "5",        "")]     // el 5 de la calle no se pierde
    [InlineData("CALLE 5 #5",             "CALLE 5",         "5",        null,    "CALLE 5",     "5",        "")]
    [InlineData("NOGAL #MANZANA 24 LT 3", "NOGAL",           "MANZANA 24 LT 3", null, "NOGAL",   "MANZANA 24 LT 3", "")] // largo, pero idéntico a sus columnas
    [InlineData("NOGAL #77 Int.3",        null,              null,       null,    "NOGAL",       "77",       "3")]    // alta anterior: solo direccion
    [InlineData("NOGAL 77",               "NOGAL",           "77",       null,    "NOGAL",       "77",       "")]     // direccion sin "#"
    [InlineData("NOGAL",                  null,              "78",       null,    "NOGAL",       "78",       "")]     // editado antes desde el crédito
    public void MismoDomicilio(
        string? direccion, string? calle, string? ext, string? interior,
        string esperaCalle, string esperaExt, string esperaInt)
    {
        var r = DomicilioHelper.Resolver(direccion, calle, ext, interior);
        Assert.Equal((esperaCalle, esperaExt, esperaInt), (r.calle, r.num_ext, r.numero_int));
        Assert.Equal(DomicilioHelper.Unir(esperaCalle, esperaExt, esperaInt), r.texto);
        Assert.Null(r.alterno);
    }

    // ── Solo columnas separadas: los documentos salían sin la calle ────────

    [Fact]
    public void SinDireccion_SeArmaConLasColumnas()
    {
        var r = DomicilioHelper.Resolver(null, "NOGAL MZ 6", "MZ 6", "LT 18");
        Assert.Equal("NOGAL #MZ 6 Int.LT 18", r.texto);
        Assert.Equal(("NOGAL", "MZ 6", "LT 18"), (r.calle, r.num_ext, r.numero_int));
        Assert.Null(r.alterno);
    }

    [Fact]
    public void SinNingunDomicilio_QuedaVacio()
    {
        var r = DomicilioHelper.Resolver(null, "", "  ", null);
        Assert.Equal(("", "", "", ""), (r.calle, r.num_ext, r.numero_int, r.texto));
        Assert.Null(r.alterno);
    }

    // ── Dos domicilios distintos: manda direccion y se avisa del otro ──────

    [Theory]
    [InlineData("nogal",           "FRESNO 153",   "153",  null, "nogal",           "FRESNO #153")]
    [InlineData("NOGAL #3 Int.1",  "FRESNO M 5",   "M 5",  "1",  "NOGAL #3 Int.1",  "FRESNO #M 5 Int.1")]
    [InlineData("CERRADA #66",     "CERRADA 22",   "22",   null, "CERRADA #66",     "CERRADA #22")]           // misma calle, otro número
    [InlineData("NOGAL #7 Int.A",  "NOGAL 7",      "7",    "B",  "NOGAL #7 Int.A",  "NOGAL #7 Int.B")]        // solo cambia el interior
    [InlineData("NOGAL M2 L11",    "NOGAL",        "2",    "11", "NOGAL M2 L11",    "NOGAL #2 Int.11")]       // dudoso: lo decide una persona
    [InlineData("NOGAL",           "NOGAL 77",     "78",   null, "NOGAL",           "NOGAL 77 #78")]          // columnas que se contradicen entre sí
    [InlineData("NOGAL #MANZANA 24 Int.LOTE 8", "FRESNO 3 2", "3 2", "LOTE 8", "NOGAL #MANZANA 24 Int.LOTE 8", "FRESNO #3 2 Int.LOTE 8")]
    public void DomiciliosDistintos_MandaDireccionYSeConservaElOtro(
        string direccion, string calle, string ext, string? interior, string texto, string alterno)
    {
        var r = DomicilioHelper.Resolver(direccion, calle, ext, interior);
        Assert.Equal(texto, r.texto);
        Assert.Equal(alterno, r.alterno!.texto);
        // Calle y números son los de esta dirección, no una mezcla con la otra
        Assert.Equal(texto, DomicilioHelper.Unir(r.calle, r.num_ext, r.numero_int));
    }

    // ── Texto libre: nunca se recorta ni se adivina ────────────────────────

    [Theory]
    [InlineData("NOGAL #77 ENTRE PUEBLA Y OAXACA")]
    [InlineData("PRIV #3 DE MAYO #12")]
    [InlineData("DOMICILIO CONOCIDO")]
    [InlineData("#77")]
    public void TextoQueNoSeReconoce_QuedaCompletoEnCalle(string direccion)
    {
        var r = DomicilioHelper.Resolver(direccion, null, null, null);
        Assert.Equal((direccion, "", ""), (r.calle, r.num_ext, r.numero_int));
        Assert.Equal(direccion, r.texto);
    }

    // ── Lo que se guarda desde la ficha se vuelve a leer igual ─────────────

    [Fact]
    public void GuardarYVolverALeer_DaLosMismosCampos()
    {
        foreach (var calle in new[] { "NOGAL", "CALLE 5", "5 DE MAYO", "AV. JUÁREZ PTE.", "C-12", "" })
            foreach (var ext in new[] { "", "5", "77", "12 A", "S/N", "MZ 4 LT 18 BIS" })
                foreach (var interior in new[] { "", "3", "DEPTO 2" })
                {
                    var r = DomicilioHelper.Resolver(DomicilioHelper.Unir(calle, ext, interior), calle, ext, interior);
                    Assert.Equal((calle, ext, interior), (r.calle, r.num_ext, r.numero_int));
                    Assert.Null(r.alterno);
                }
    }
}
