using Microsoft.EntityFrameworkCore;
using PubService.Domain.Entities;
using PubService.Domain.Interfaces;
using PubService.Persistence.Data;

namespace PubService.Persistence.Repositories;

public class PublicacionRepository : IPublicacionRepository
{
    private readonly ApplicationDbContext _context;

    public PublicacionRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Publicacion?> GetByIdAsync(string id) =>
        await _context.Publicaciones.FirstOrDefaultAsync(p => p.Id == id);

    public async Task<IReadOnlyList<Publicacion>> GetAllAsync() =>
        await _context.Publicaciones.ToListAsync();

    public async Task<IReadOnlyList<Publicacion>> GetByUserIdAsync(string userId) =>
        await _context.Publicaciones.Where(p => p.UserId == userId).ToListAsync();

    public async Task<Publicacion> CreateAsync(Publicacion publicacion)
    {
        await _context.Publicaciones.AddAsync(publicacion);
        await _context.SaveChangesAsync();
        return publicacion;
    }

    public async Task<Publicacion> UpdateAsync(Publicacion publicacion)
    {
        _context.Publicaciones.Update(publicacion);
        await _context.SaveChangesAsync();
        return publicacion;
    }

    public async Task<bool> DeleteAsync(string id, string userId)
    {
        var pub = await _context.Publicaciones
            .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);
        if (pub == null) return false;
        _context.Publicaciones.Remove(pub);
        await _context.SaveChangesAsync();
        return true;
    }
}