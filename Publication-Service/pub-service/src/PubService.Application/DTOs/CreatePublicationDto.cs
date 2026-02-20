namespace PubService.Application.DTOs;

public class CreatePublicacionDto
{
    public string Titulo { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public string Contenido { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
}