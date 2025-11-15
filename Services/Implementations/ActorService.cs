using Microsoft.EntityFrameworkCore;
using movies_site_scraper.Data;
using movies_site_scraper.Models.Domain;
using movies_site_scraper.Models.DTOs;
using movies_site_scraper.Models.Requests;
using movies_site_scraper.Services.Interfaces;

namespace movies_site_scraper.Services.Implementations;

public class ActorService : IActorService
{
    private readonly ActorDbContext _context;
    private readonly ILogger<ActorService> _logger;
    private readonly IConfiguration _configuration;

    public ActorService(
        ActorDbContext context,
        ILogger<ActorService> logger,
        IConfiguration configuration)
    {
        _context = context;
        _logger = logger;
        _configuration = configuration;
    }

    public async Task<PaginatedResponse<ActorSummaryDto>> GetActorsAsync(ActorFilterRequest request)
    {
        // Validate and set pagination defaults
        var maxPageSize = _configuration.GetValue<int>("PaginationSettings:MaxPageSize", 100);
        var pageSize = Math.Min(request.PageSize > 0 ? request.PageSize : 10, maxPageSize);
        var page = request.Page > 0 ? request.Page : 1;

        // Build query
        var query = _context.Actors.AsQueryable();

        // Apply filters
        if (!string.IsNullOrWhiteSpace(request.Name))
        {
            query = query.Where(a => a.Name.Contains(request.Name));
        }

        if (request.RankFrom.HasValue)
        {
            query = query.Where(a => a.Rank >= request.RankFrom.Value);
        }

        if (request.RankTo.HasValue)
        {
            query = query.Where(a => a.Rank <= request.RankTo.Value);
        }

        // Get total count
        var totalCount = await query.CountAsync();

        // Apply pagination
        var actors = await query
            .OrderBy(a => a.Rank)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(a => new ActorSummaryDto
            {
                Id = a.Id,
                Name = a.Name
            })
            .ToListAsync();

        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        return new PaginatedResponse<ActorSummaryDto>
        {
            Data = actors,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = totalPages,
            HasPrevious = page > 1,
            HasNext = page < totalPages
        };
    }

    public async Task<ActorDto?> GetActorByIdAsync(int id)
    {
        var actor = await _context.Actors.FindAsync(id);

        if (actor == null)
            return null;

        return MapToActorDto(actor);
    }

    public async Task<ActorDto> CreateActorAsync(CreateActorDto createDto)
    {
        // Check if rank already exists
        var existingActor = await _context.Actors
            .FirstOrDefaultAsync(a => a.Rank == createDto.Rank);

        if (existingActor != null)
        {
            throw new InvalidOperationException($"Rank {createDto.Rank} is already assigned to another actor");
        }

        var now = DateTime.UtcNow;
        var actor = new Actor
        {
            Name = createDto.Name,
            Rank = createDto.Rank,
            ImageUrl = createDto.ImageUrl ?? string.Empty,
            ProfileUrl = createDto.ProfileUrl ?? string.Empty,
            KnownFor = createDto.KnownFor ?? new List<string>(),
            Bio = createDto.Bio ?? string.Empty,
            Source = "Manual",
            CreatedAt = now,
            UpdatedAt = now
        };

        _context.Actors.Add(actor);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Created new actor with ID {Id} and Rank {Rank}", actor.Id, actor.Rank);

        return MapToActorDto(actor);
    }

    public async Task<ActorDto?> UpdateActorAsync(int id, UpdateActorDto updateDto)
    {
        var actor = await _context.Actors.FindAsync(id);

        if (actor == null)
            return null;

        // Check if updating to a duplicate rank
        if (updateDto.Rank.HasValue && updateDto.Rank.Value != actor.Rank)
        {
            var existingActor = await _context.Actors
                .FirstOrDefaultAsync(a => a.Rank == updateDto.Rank.Value);

            if (existingActor != null)
            {
                throw new InvalidOperationException($"Rank {updateDto.Rank.Value} is already assigned to another actor");
            }

            actor.Rank = updateDto.Rank.Value;
        }

        // Update fields if provided
        if (!string.IsNullOrWhiteSpace(updateDto.Name))
            actor.Name = updateDto.Name;

        if (updateDto.ImageUrl != null)
            actor.ImageUrl = updateDto.ImageUrl;

        if (updateDto.ProfileUrl != null)
            actor.ProfileUrl = updateDto.ProfileUrl;

        if (updateDto.KnownFor != null)
            actor.KnownFor = updateDto.KnownFor;

        if (updateDto.Bio != null)
            actor.Bio = updateDto.Bio;

        actor.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        _logger.LogInformation("Updated actor with ID {Id}", id);

        return MapToActorDto(actor);
    }

    public async Task<bool> DeleteActorAsync(int id)
    {
        var actor = await _context.Actors.FindAsync(id);

        if (actor == null)
            return false;

        _context.Actors.Remove(actor);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Deleted actor with ID {Id}", id);

        return true;
    }

    private static ActorDto MapToActorDto(Actor actor)
    {
        return new ActorDto
        {
            Id = actor.Id,
            Name = actor.Name,
            Rank = actor.Rank,
            ImageUrl = actor.ImageUrl,
            ProfileUrl = actor.ProfileUrl,
            KnownFor = actor.KnownFor,
            Bio = actor.Bio,
            Source = actor.Source
        };
    }
}

