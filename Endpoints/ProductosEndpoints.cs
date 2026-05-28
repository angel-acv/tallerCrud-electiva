using Microsoft.EntityFrameworkCore;
using TallerCRUD.Data;
using TallerCRUD.DTOs;
using TallerCRUD.Models;

namespace TallerCRUD.Endpoints;

public static class ProductosEndpoints
{
    public static void MapProductosEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/productos")
                       .WithTags("Productos");

        group.MapPost("/", async (CrearProductoDto dto, AppDbContext db) =>
        {
            if (string.IsNullOrWhiteSpace(dto.Nombre))
                return Results.BadRequest("El nombre del producto es obligatorio.");

            if (dto.Precio < 0)
                return Results.BadRequest("El precio no puede ser negativo.");

            if (dto.Stock < 0)
                return Results.BadRequest("El stock no puede ser negativo.");

            var categoriaExiste = await db.Categorias.AnyAsync(c => c.Id == dto.CategoriaId);
            if (!categoriaExiste)
                return Results.BadRequest($"No existe una categoría con ID {dto.CategoriaId}.");

            var producto = new Producto
            {
                Nombre = dto.Nombre.Trim(),
                Descripcion = dto.Descripcion?.Trim(),
                Precio = dto.Precio,
                Stock = dto.Stock,
                CategoriaId = dto.CategoriaId
            };

            db.Productos.Add(producto);
            await db.SaveChangesAsync();

            await db.Entry(producto).Reference(p => p.Categoria).LoadAsync();

            var response = MapToDto(producto);
            return Results.Created($"/api/productos/{producto.Id}", response);
        });

        group.MapGet("/", async (AppDbContext db) =>
        {
            var productos = await db.Productos
                .Include(p => p.Categoria)
                .Select(p => MapToDto(p))
                .ToListAsync();

            return Results.Ok(productos);
        });

        group.MapGet("/{id:int}", async (int id, AppDbContext db) =>
        {
            var producto = await db.Productos
                .Include(p => p.Categoria)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (producto is null)
                return Results.NotFound($"No se encontró el producto con ID {id}.");

            return Results.Ok(MapToDto(producto));
        });

        group.MapPut("/{id:int}", async (int id, ActualizarProductoDto dto, AppDbContext db) =>
        {
            var producto = await db.Productos
                .Include(p => p.Categoria)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (producto is null)
                return Results.NotFound($"No se encontró el producto con ID {id}.");

            if (string.IsNullOrWhiteSpace(dto.Nombre))
                return Results.BadRequest("El nombre del producto es obligatorio.");

            if (dto.Precio < 0)
                return Results.BadRequest("El precio no puede ser negativo.");

            if (dto.Stock < 0)
                return Results.BadRequest("El stock no puede ser negativo.");

            if (dto.CategoriaId != producto.CategoriaId)
            {
                var categoriaExiste = await db.Categorias.AnyAsync(c => c.Id == dto.CategoriaId);
                if (!categoriaExiste)
                    return Results.BadRequest($"No existe una categoría con ID {dto.CategoriaId}.");
            }

            producto.Nombre = dto.Nombre.Trim();
            producto.Descripcion = dto.Descripcion?.Trim();
            producto.Precio = dto.Precio;
            producto.Stock = dto.Stock;
            producto.CategoriaId = dto.CategoriaId;

            await db.SaveChangesAsync();

            await db.Entry(producto).Reference(p => p.Categoria).LoadAsync();

            return Results.Ok(MapToDto(producto));
        });

        group.MapDelete("/{id:int}", async (int id, AppDbContext db) =>
        {
            var producto = await db.Productos.FindAsync(id);
            if (producto is null)
                return Results.NotFound($"No se encontró el producto con ID {id}.");

            db.Productos.Remove(producto);
            await db.SaveChangesAsync();
            return Results.NoContent();
        });
    }

    private static ProductoResponseDto MapToDto(Producto p) =>
        new(p.Id, p.Nombre, p.Descripcion, p.Precio, p.Stock, p.CategoriaId, p.Categoria.Nombre);
}
