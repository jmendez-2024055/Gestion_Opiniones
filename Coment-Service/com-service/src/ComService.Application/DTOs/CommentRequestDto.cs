namespace ComService.Application.DTOs
{
    public class CommentRequestDto
    {
        public string Content { get; set; } = string.Empty;
        public int PostId { get; set; }
    }

    public class CommentUpdateDto
    {
        public string Content { get; set; } = string.Empty;
    }

    public class CommentResponseDto
    {
        public int Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public int UserId { get; set; }
        public int PostId { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}