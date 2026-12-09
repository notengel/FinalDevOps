namespace HolaMundo;

public static class Saludo
{
    public static string Obtener(string? nombre = null) =>
        string.IsNullOrWhiteSpace(nombre) ? "Hola Mundo" : $"Hola {nombre.Trim()}";
}
