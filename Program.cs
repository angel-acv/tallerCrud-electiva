using Microsoft.EntityFrameworkCore;
using TallerCRUD.Data;
using TallerCRUD.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")
        ?? "Data Source=tienda.db"));

builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.MapCategoriasEndpoints();
app.MapProductosEndpoints();

app.MapGet("/", () => Results.Ok(new
{
    mensaje = "API Taller CRUD Relacional",
    version = "1.0",
    endpoints = new[]
    {
        "GET  /api/categorias",
        "POST /api/categorias",
        "GET  /api/categorias/{id}",
        "PUT  /api/categorias/{id}",
        "DELETE /api/categorias/{id}",
        "GET  /api/productos",
        "POST /api/productos",
        "GET  /api/productos/{id}",
        "PUT  /api/productos/{id}",
        "DELETE /api/productos/{id}"
    }
}));

app.Run();
