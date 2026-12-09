using HolaMundo;
using Xunit;

public class SaludoTests
{
    [Fact]
    public void SinNombre_RetornaHolaMundo() =>
        Assert.Equal("Hola Mundo", Saludo.Obtener());

    [Fact]
    public void ConNombre_RetornaSaludoPersonalizado() =>
        Assert.Equal("Hola Engel", Saludo.Obtener(" Engel "));
}
