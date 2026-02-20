using ComService.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ComService.Domain.Interfaces
{
    public interface ICommentRepository
    {
        // Obtener un comentario por su ID para validar al dueño
        Task<Comment?> GetByIdAsync(int id);
        
        // Obtener todos los comentarios de una publicación específica
        Task<IEnumerable<Comment>> GetByPostIdAsync(int postId);
        
        // Acciones principales
        Task AddAsync(Comment comment);
        Task UpdateAsync(Comment comment);
        Task DeleteAsync(Comment comment);
    }
}