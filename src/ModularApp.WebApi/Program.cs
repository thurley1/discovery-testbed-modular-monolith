using ModularApp.WebApi.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.MapGroup("/api/orders").MapOrderEndpoints();
app.MapGroup("/api/inventory").MapInventoryEndpoints();

app.Run();

public partial class Program { }
