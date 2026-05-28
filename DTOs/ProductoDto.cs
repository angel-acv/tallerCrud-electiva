namespace TallerCRUD.DTOs;

public record CrearProductoDto(
    string Nombre,
    string? Descripcion,
    decimal Precio,
    int Stock,
    int CategoriaId
);

public record ActualizarProductoDto(
    string Nombre,
    string? Descripcion,
    decimal Precio,
    int Stock,
    int CategoriaId
);

public record ProductoResponseDto(
    int Id,
    string Nombre,
    string? Descripcion,
    decimal Precio,
    int Stock,
    int CategoriaId,
    string CategoriaNombre
);
