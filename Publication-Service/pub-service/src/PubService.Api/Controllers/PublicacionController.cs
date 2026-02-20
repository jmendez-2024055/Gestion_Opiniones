using Microsoft.AspNetCore.Mvc;
using PubService.Application.DTOs;
using PubService.Application.Interfaces;
using System.Security.Claims;

namespace PubService.Api.Controllers;

[ApiController]
[Route("api/publicaciones")]
public class PublicacionController : ControllerBase
{
    private readonly IPublicacionService _service;

    public PublicacionController(IPublicacionService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var result = await _service.GetByIdAsync(id);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetByUserId(string userId)
    {
        var result = await _service.GetByUserIdAsync(userId);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePublicacionDto dto)
    {
        var result = await _service.CreateAsync(dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, [FromQuery] string userId, [FromBody] UpdatePublicacionDto dto)
    {
        var result = await _service.UpdateAsync(id, userId, dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id, [FromQuery] string userId)
    {
        var result = await _service.DeleteAsync(id, userId);
        return result.Success ? Ok(result) : BadRequest(result);
    }
}