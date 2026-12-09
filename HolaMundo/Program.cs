using HolaMundo;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", (string? nombre) => Saludo.Obtener(nombre));

var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
app.Run($"http://0.0.0.0:{port}");
