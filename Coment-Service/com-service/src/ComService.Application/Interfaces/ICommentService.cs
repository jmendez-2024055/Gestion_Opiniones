using ComService.Application.DTOs;

namespace ComService.Application.Interfaces
{
    public interface ICommentService
    {
        Task<CommentResponseDto> CreateCommentAsync(CommentRequestDto dto, int userId);
        Task<bool> UpdateCommentAsync(int id, CommentUpdateDto dto, int userId);
        Task<bool> DeleteCommentAsync(int id, int userId);
        Task<IEnumerable<CommentResponseDto>> GetCommentsByPostAsync(int postId);
    }
}