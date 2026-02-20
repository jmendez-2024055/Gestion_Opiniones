using PubService.Domain.Entities;

namespace PubService.Domain.Interfaces;

public interface IPublicacionRepository
{
    Task<Publicacion?> GetByIdAsync(string id);
    Task<IReadOnlyList<Publicacion>> GetAllAsync();
    Task<IReadOnlyList<Publicacion>> GetByUserIdAsync(string userId);
    Task<Publicacion> CreateAsync(Publicacion publicacion);
    Task<Publicacion> UpdateAsync(Publicacion publicacion);
    Task<bool> DeleteAsync(string id, string userId);
}