using ComService.Application.DTOs;
using ComService.Application.Interfaces;
using ComService.Domain.Entities;
using ComService.Domain.Interfaces;

namespace ComService.Application.Services
{
    public class CommentService : ICommentService
    {
        private readonly ICommentRepository _repository;

        public CommentService(ICommentRepository repository)
        {
            _repository = repository;
        }

        public async Task<CommentResponseDto> CreateCommentAsync(CommentRequestDto dto, int userId)
        {
            var comment = new Comment
            {
                Content = dto.Content,
                PostId = dto.PostId,
                UserId = userId
            };

            await _repository.AddAsync(comment);

            return new CommentResponseDto {
                Id = comment.Id,
                Content = comment.Content,
                UserId = comment.UserId,
                PostId = comment.PostId,
                CreatedAt = comment.CreatedAt
            };
        }

        public async Task<bool> UpdateCommentAsync(int id, CommentUpdateDto dto, int userId)
        {
            var comment = await _repository.GetByIdAsync(id);

            // VALIDACIÓN DE SEGURIDAD: Si no existe o no es el dueño, rechazar
            if (comment == null || comment.UserId != userId)
                return false;

            comment.Content = dto.Content;
            await _repository.UpdateAsync(comment);
            return true;
        }

        public async Task<bool> DeleteCommentAsync(int id, int userId)
        {
            var comment = await _repository.GetByIdAsync(id);

            // VALIDACIÓN DE SEGURIDAD: Solo el autor puede eliminar
            if (comment == null || comment.UserId != userId)
                return false;

            await _repository.DeleteAsync(comment);
            return true;
        }

        public async Task<IEnumerable<CommentResponseDto>> GetCommentsByPostAsync(int postId)
        {
            var comments = await _repository.GetByPostIdAsync(postId);
            return comments.Select(c => new CommentResponseDto {
                Id = c.Id,
                Content = c.Content,
                UserId = c.UserId,
                PostId = c.PostId,
                CreatedAt = c.CreatedAt
            });
        }
    }
}