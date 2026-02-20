namespace PubService.Application.DTOs;

public class PublicacionResponseDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public PublicacionDto? Publicacion { get; set; }
    public IReadOnlyList<PublicacionDto>? Publicaciones { get; set; }
}

public class PublicacionDto
{
    public string Id { get; set; } = string.Empty;
    public string Titulo { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public string Contenido { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}