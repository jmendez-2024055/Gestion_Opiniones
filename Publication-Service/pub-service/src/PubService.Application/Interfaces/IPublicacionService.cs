using PubService.Application.DTOs;

namespace PubService.Application.Interfaces;

public interface IPublicacionService
{
    Task<PublicacionResponseDto> GetAllAsync();
    Task<PublicacionResponseDto> GetByIdAsync(string id);
    Task<PublicacionResponseDto> GetByUserIdAsync(string userId);
    Task<PublicacionResponseDto> CreateAsync(CreatePublicacionDto dto);
    Task<PublicacionResponseDto> UpdateAsync(string id, string userId, UpdatePublicacionDto dto);
    Task<PublicacionResponseDto> DeleteAsync(string id, string userId);
}