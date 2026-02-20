using PubService.Application.DTOs;
using PubService.Application.Interfaces;
using PubService.Domain.Entities;
using PubService.Domain.Interfaces;

namespace PubService.Application.Services;

public class PublicacionService : IPublicacionService
{
    private readonly IPublicacionRepository _repo;

    public PublicacionService(IPublicacionRepository repo)
    {
        _repo = repo;
    }

    public async Task<PublicacionResponseDto> GetAllAsync()
    {
        var pubs = await _repo.GetAllAsync();
        return new PublicacionResponseDto
        {
            Success = true,
            Publicaciones = pubs.Select(MapToDto).ToList()
        };
    }

    public async Task<PublicacionResponseDto> GetByIdAsync(string id)
    {
        var pub = await _repo.GetByIdAsync(id);
        if (pub == null)
            return new PublicacionResponseDto { Success = false, Message = "Publicación no encontrada" };

        return new PublicacionResponseDto { Success = true, Publicacion = MapToDto(pub) };
    }

    public async Task<PublicacionResponseDto> GetByUserIdAsync(string userId)
    {
        var pubs = await _repo.GetByUserIdAsync(userId);
        return new PublicacionResponseDto
        {
            Success = true,
            Publicaciones = pubs.Select(MapToDto).ToList()
        };
    }

    public async Task<PublicacionResponseDto> CreateAsync(CreatePublicacionDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Titulo) ||
            string.IsNullOrWhiteSpace(dto.Categoria) ||
            string.IsNullOrWhiteSpace(dto.Contenido))
        {
            return new PublicacionResponseDto { Success = false, Message = "Todos los campos son requeridos" };
        }

        var pub = new Publicacion
        {
            Id = Guid.NewGuid().ToString("N")[..16],
            Titulo = dto.Titulo.Trim(),
            Categoria = dto.Categoria.Trim(),
            Contenido = dto.Contenido.Trim(),
            UserId = dto.UserId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var created = await _repo.CreateAsync(pub);
        return new PublicacionResponseDto { Success = true, Message = "Publicación creada", Publicacion = MapToDto(created) };
    }

    public async Task<PublicacionResponseDto> UpdateAsync(string id, string userId, UpdatePublicacionDto dto)
    {
        var pub = await _repo.GetByIdAsync(id);
        if (pub == null)
            return new PublicacionResponseDto { Success = false, Message = "Publicación no encontrada" };

        if (pub.UserId != userId)
            return new PublicacionResponseDto { Success = false, Message = "No tienes permiso para editar esta publicación" };

        pub.Titulo = dto.Titulo.Trim();
        pub.Categoria = dto.Categoria.Trim();
        pub.Contenido = dto.Contenido.Trim();
        pub.UpdatedAt = DateTime.UtcNow;

        var updated = await _repo.UpdateAsync(pub);
        return new PublicacionResponseDto { Success = true, Message = "Publicación actualizada", Publicacion = MapToDto(updated) };
    }

    public async Task<PublicacionResponseDto> DeleteAsync(string id, string userId)
    {
        var pub = await _repo.GetByIdAsync(id);
        if (pub == null)
            return new PublicacionResponseDto { Success = false, Message = "Publicación no encontrada" };

        if (pub.UserId != userId)
            return new PublicacionResponseDto { Success = false, Message = "No tienes permiso para eliminar esta publicación" };

        await _repo.DeleteAsync(id, userId);
        return new PublicacionResponseDto { Success = true, Message = "Publicación eliminada" };
    }

    private PublicacionDto MapToDto(Publicacion p) => new()
    {
        Id = p.Id,
        Titulo = p.Titulo,
        Categoria = p.Categoria,
        Contenido = p.Contenido,
        UserId = p.UserId,
        CreatedAt = p.CreatedAt,
        UpdatedAt = p.UpdatedAt
    };
}