using System;

namespace ComService.Domain.Entities
{
    public class Comment
    {
        public int Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Relación con el Usuario (Quien comenta)
        public int UserId { get; set; }
        
        // Relación con la Publicación (A qué post pertenece)
        public int PostId { get; set; }
    }
}