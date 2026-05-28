namespace TallerCRUD.DTOs;

public record CrearCategoriaDto(string Nombre, string? Descripcion);

public record CategoriaResponseDto(int Id, string Nombre, string? Descripcion);
