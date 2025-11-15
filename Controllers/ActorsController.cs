using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using movies_site_scraper.Models.DTOs;
using movies_site_scraper.Models.Requests;
using movies_site_scraper.Services.Interfaces;

namespace movies_site_scraper.Controllers;

[ApiController]
[Route("api/actors")]
[Authorize]
public class ActorsController : ControllerBase
{
    private readonly IActorService _actorService;
    private readonly ILogger<ActorsController> _logger;

    public ActorsController(
        IActorService actorService,
        ILogger<ActorsController> logger)
    {
        _actorService = actorService;
        _logger = logger;
    }

    /// <summary>
    /// Get all actors with pagination and filtering
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedResponse<ActorSummaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<PaginatedResponse<ActorSummaryDto>>> GetActors(
        [FromQuery] ActorFilterRequest request)
    {
        try
        {
            var result = await _actorService.GetActorsAsync(request);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting actors");
            throw;
        }
    }

    /// <summary>
    /// Get actor details by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ActorDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ActorDto>> GetActor(int id)
    {
        var actor = await _actorService.GetActorByIdAsync(id);

        if (actor == null)
        {
            return NotFound(new
            {
                error = "NotFound",
                message = $"Actor with ID {id} not found"
            });
        }

        return Ok(actor);
    }

    /// <summary>
    /// Create a new actor
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ActorDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ActorDto>> CreateActor([FromBody] CreateActorDto createDto)
    {
        try
        {
            var actor = await _actorService.CreateActorAsync(createDto);
            return CreatedAtAction(nameof(GetActor), new { id = actor.Id }, actor);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                error = "ValidationError",
                message = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating actor");
            throw;
        }
    }

    /// <summary>
    /// Update an existing actor
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ActorDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ActorDto>> UpdateActor(int id, [FromBody] UpdateActorDto updateDto)
    {
        try
        {
            var actor = await _actorService.UpdateActorAsync(id, updateDto);

            if (actor == null)
            {
                return NotFound(new
                {
                    error = "NotFound",
                    message = $"Actor with ID {id} not found"
                });
            }

            return Ok(actor);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                error = "ValidationError",
                message = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating actor with ID {Id}", id);
            throw;
        }
    }

    /// <summary>
    /// Delete an actor
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> DeleteActor(int id)
    {
        var deleted = await _actorService.DeleteActorAsync(id);

        if (!deleted)
        {
            return NotFound(new
            {
                error = "NotFound",
                message = $"Actor with ID {id} not found"
            });
        }

        return NoContent();
    }
}

