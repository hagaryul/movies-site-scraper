using movies_site_scraper.Models.Domain;
using movies_site_scraper.Models.DTOs;
using movies_site_scraper.Models.Requests;

namespace movies_site_scraper.Services.Interfaces;

public interface IActorService
{
    Task<PaginatedResponse<ActorSummaryDto>> GetActorsAsync(ActorFilterRequest request);
    Task<ActorDto?> GetActorByIdAsync(int id);
    Task<ActorDto> CreateActorAsync(CreateActorDto createDto);
    Task<ActorDto?> UpdateActorAsync(int id, UpdateActorDto updateDto);
    Task<bool> DeleteActorAsync(int id);
}

