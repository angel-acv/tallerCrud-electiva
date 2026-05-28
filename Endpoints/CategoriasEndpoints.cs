using Microsoft.EntityFrameworkCore;
using TallerCRUD.Data;
using TallerCRUD.DTOs;
using TallerCRUD.Models;

namespace TallerCRUD.Endpoints;

public static class CategoriasEndpoints
{
    public static void MapCategoriasEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/categorias")
                       .WithTags("Categorias");

        group.MapPost("/", async (CrearCategoriaDto dto, AppDbContext db) =>
        {
            if (string.IsNullOrWhiteSpace(dto.Nombre))
                return Results.BadRequest("El nombre de la categoría es obligatorio.");

            var categoria = new Categoria
            {
                Nombre = dto.Nombre.Trim(),
                Descripcion = dto.Descripcion?.Trim()
            };

            db.Categorias.Add(categoria);
            await db.SaveChangesAsync();

            var response = new CategoriaResponseDto(categoria.Id, categoria.Nombre, categoria.Descripcion);
            return Results.Created($"/api/categorias/{categoria.Id}", response);
        });

        group.MapGet("/", async (AppDbContext db) =>
        {
            var categorias = await db.Categorias
                .Select(c => new CategoriaResponseDto(c.Id, c.Nombre, c.Descripcion))
                .ToListAsync();

            return Results.Ok(categorias);
        });

        group.MapGet("/{id:int}", async (int id, AppDbContext db) =>
        {
            var categoria = await db.Categorias.FindAsync(id);
            if (categoria is null)
                return Results.NotFound($"No se encontró la categoría con ID {id}.");

            return Results.Ok(new CategoriaResponseDto(categoria.Id, categoria.Nombre, categoria.Descripcion));
        });

        group.MapPut("/{id:int}", async (int id, CrearCategoriaDto dto, AppDbContext db) =>
        {
            var categoria = await db.Categorias.FindAsync(id);
            if (categoria is null)
                return Results.NotFound($"No se encontró la categoría con ID {id}.");

            if (string.IsNullOrWhiteSpace(dto.Nombre))
                return Results.BadRequest("El nombre de la categoría es obligatorio.");

            categoria.Nombre = dto.Nombre.Trim();
            categoria.Descripcion = dto.Descripcion?.Trim();

            await db.SaveChangesAsync();
            return Results.Ok(new CategoriaResponseDto(categoria.Id, categoria.Nombre, categoria.Descripcion));
        });

        group.MapDelete("/{id:int}", async (int id, AppDbContext db) =>
        {
            var categoria = await db.Categorias
                .Include(c => c.Productos)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (categoria is null)
                return Results.NotFound($"No se encontró la categoría con ID {id}.");

            if (categoria.Productos.Any())
                return Results.Conflict(
                    $"No se puede eliminar la categoría '{categoria.Nombre}' porque tiene {categoria.Productos.Count} producto(s) asociado(s).");

            db.Categorias.Remove(categoria);
            await db.SaveChangesAsync();
            return Results.NoContent();
        });
    }
}
