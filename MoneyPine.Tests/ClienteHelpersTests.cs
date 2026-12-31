using ApiEjemplo.Helpers;
using Xunit;

namespace MoneyPine.Tests;

/// <summary>
/// Pruebas de los datos del cliente que otras pantallas leen de usuario.apellido
/// y de los textos únicos de sexo, estado civil y tipo de cliente.
/// </summary>
public class ClienteHelpersTests
{
    [Theory]
    // usuario.apellido, paterno/materno antes, paterno/materno nuevos, esperado
    [InlineData("LIMA",         "LIMA",   "SOTO",  "LIMAS",  "SOTO",  "LIMAS")]        // alta: solo paterno
    [InlineData("GARCIA LOPEZ", "GARCIA", "LOPEZ", "GARZA",  "LOPEZ", "GARZA LOPEZ")]  // migrado: ambos
    [InlineData("GARCIA LOPEZ", "GARCIA", "LOPEZ", "GARCIA", "LOPES", "GARCIA LOPES")] // cambia solo el materno
    [InlineData("LIMA",         null,     null,    "LIMAS",  "SOTO",  "LIMAS")]        // alta vieja: sin paterno propio
    [InlineData("GARCIA LOPEZ", null,     "LOPEZ", "GARCIA", "LOPEZ", "GARCIA LOPEZ")] // migrado sin paterno: se separa
    [InlineData("-",            null,     null,    "LIMA",   "SOTO",  "LIMA")]         // "-" es el relleno del alta
    public void CorregirApellidos_SeReflejaEnUsuario(
        string usuario, string? patAntes, string? matAntes, string? pat, string? mat, string esperado)
        => Assert.Equal(esperado, NombreHelper.SincronizarApellido(usuario, patAntes, matAntes, pat, mat));

    [Theory]
    [InlineData("LIMA",         "LIMA",   "SOTO",  "LIMA",   "SOTO")]  // guardar sin cambios
    [InlineData("GARCIA LOPEZ", null,     "LOPEZ", "GARCIA LOPEZ", "LOPEZ")]
    [InlineData("",             "CHAVEZ", "ROJAS", "CHAVES", "ROJAS")] // migrado con todo en usuario.nombre
    [InlineData("OTRO DATO",    "GARCIA", "LOPEZ", "GARZA",  "LOPEZ")] // no coincide: no se adivina
    [InlineData("LIMA",         "LIMA",   "SOTO",  null,     "SOTO")]
    public void SiNoHayCambioONoSeReconoce_NoSeToca(
        string usuario, string? patAntes, string? matAntes, string? pat, string? mat)
        => Assert.Equal(usuario, NombreHelper.SincronizarApellido(usuario, patAntes, matAntes, pat, mat));

    [Fact]
    public void TextosDeLaPantallaAnterior_SeTraducen()
    {
        Assert.Equal("MUJER", ValoresClienteHelper.Sexo("Femenino"));
        Assert.Equal("HOMBRE", ValoresClienteHelper.Sexo("Masculino"));
        Assert.Equal("SOLTERO(A)", ValoresClienteHelper.EstadoCivil("Soltero"));
        Assert.Equal("UNION LIBRE", ValoresClienteHelper.EstadoCivil("Unión libre"));
        Assert.Equal("CONCUBINATO", ValoresClienteHelper.EstadoCivil("Concubinato"));
        Assert.Equal("Titular fisica (persona fisica)", ValoresClienteHelper.TipoCliente("TitularFisica"));
    }

    [Fact]
    public void ValoresActualesVaciosODesconocidos_QuedanIgual()
    {
        Assert.Equal("MUJER", ValoresClienteHelper.Sexo("MUJER"));
        Assert.Equal("", ValoresClienteHelper.Sexo(""));
        Assert.Null(ValoresClienteHelper.Sexo(null));
        Assert.Equal("TITULAR_FISCAL", ValoresClienteHelper.TipoCliente("TITULAR_FISCAL"));
    }
}
