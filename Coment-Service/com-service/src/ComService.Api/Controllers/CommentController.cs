using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ComService.Application.Interfaces;
using ComService.Application.DTOs;
using System.Security.Claims;

namespace ComService.Api.Controllers
{
    [Authorize] // Bloquea el acceso si no hay un Token válido
    [ApiController]
    [Route("api/[controller]")]
    public class CommentsController : ControllerBase
    {
        private readonly ICommentService _service;

        public CommentsController(ICommentService service)
        {
            _service = service;
        }

        // POST: api/comments
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CommentRequestDto dto)
        {
            // Extraemos el ID del usuario directamente del Token (Claim)
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            
            var result = await _service.CreateCommentAsync(dto, userId);
            return Ok(result);
        }

        // GET: api/comments/post/5
        [HttpGet("post/{postId}")]
        public async Task<IActionResult> GetByPost(int postId)
        {
            var results = await _service.GetCommentsByPostAsync(postId);
            return Ok(results);
        }

        // PUT: api/comments/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CommentUpdateDto dto)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            
            var success = await _service.UpdateCommentAsync(id, dto, userId);
            
            if (!success) 
                return Forbid("No tienes permiso para editar este comentario o no existe.");

            return Ok(new { message = "Comentario actualizado con éxito" });
        }

        // DELETE: api/comments/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            
            var success = await _service.DeleteCommentAsync(id, userId);

            if (!success) 
                return Forbid("No tienes permiso para eliminar este comentario o no existe.");

            return Ok(new { message = "Comentario eliminado correctamente" });
        }
    }
}