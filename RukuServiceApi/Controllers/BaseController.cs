using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace RukuServiceApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public abstract class BaseController<TEntity, TContext>(TContext context, ILogger logger)
    : ControllerBase
    where TEntity : class
    where TContext : DbContext
{
    protected readonly TContext _context = context;
    protected readonly ILogger _logger = logger;

    protected const int DefaultPageSize = 100;
    protected const int MaxPageSize = 500;

    [HttpGet]
    public virtual async Task<ActionResult<IEnumerable<TEntity>>> GetAll(
        [FromQuery] int skip = 0,
        [FromQuery] int take = DefaultPageSize)
    {
        try
        {
            if (skip < 0) skip = 0;
            if (take <= 0 || take > MaxPageSize) take = DefaultPageSize;

            var entities = await _context.Set<TEntity>()
                .AsNoTracking()
                .OrderBy(e => EF.Property<int>(e, "Id"))
                .Skip(skip)
                .Take(take)
                .ToListAsync();
            _logger.LogInformation(
                "Fetched {Count} entities from the database (skip={Skip}, take={Take}).",
                entities.Count,
                skip,
                take
            );
            return Ok(entities);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while fetching entities.");
            throw;
        }
    }

    [HttpGet("{id:int}")]
    public virtual async Task<ActionResult<TEntity>> GetById(int id)
    {
        try
        {
            var entity = await _context.Set<TEntity>().FindAsync(id);

            if (entity == null)
            {
                _logger.LogWarning("Entity with ID {Id} not found.", id);
                return NotFound($"Entity with ID {id} not found.");
            }

            return Ok(entity);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "An error occurred while fetching the entity with ID {Id}.",
                id
            );
            throw; // Let the global exception middleware handle it
        }
    }

    [HttpPost]
    public virtual async Task<ActionResult<TEntity>> Create([FromBody] TEntity entity)
    {
        try
        {
            if (entity == null)
            {
                _logger.LogWarning("Received a null entity object in the request.");
                return BadRequest("Entity object is null.");
            }

            _context.Set<TEntity>().Add(entity);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Created a new entity.");
            return CreatedAtAction(nameof(GetById), new { id = GetEntityId(entity) }, entity);
        }
        catch (DbUpdateException ex) when (IsDuplicateKey(ex))
        {
            _logger.LogWarning(ex, "Create refused: a {Entity} with the same unique value already exists.", typeof(TEntity).Name);
            return DuplicateConflict();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while creating a new entity.");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPut("{id:int}")]
    public virtual async Task<ActionResult<TEntity>> Update(
        int id,
        [FromBody] TEntity updatedEntity
    )
    {
        try
        {
            var entity = await _context.Set<TEntity>().FindAsync(id);

            if (entity == null)
            {
                _logger.LogWarning("Entity with ID {Id} not found for update.", id);
                return NotFound($"Entity with ID {id} not found.");
            }

            // The route says which row to update. A body without an Id arrives as 0, and copying
            // that onto the tracked key makes EF Core throw.
            _context.Entry(updatedEntity).Property("Id").CurrentValue = id;
            _context.Entry(entity).CurrentValues.SetValues(updatedEntity);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Updated entity with ID {Id}.", id);
            return Ok(entity);
        }
        catch (DbUpdateException ex) when (IsDuplicateKey(ex))
        {
            _logger.LogWarning(ex, "Update of ID {Id} refused: a {Entity} with the same unique value already exists.", id, typeof(TEntity).Name);
            return DuplicateConflict();
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "An error occurred while updating the entity with ID {Id}.",
                id
            );
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpDelete("{id:int}")]
    public virtual async Task<IActionResult> Delete(int id)
    {
        try
        {
            var entity = await _context.Set<TEntity>().FindAsync(id);

            if (entity == null)
            {
                _logger.LogWarning("Entity with ID {Id} not found for deletion.", id);
                return NotFound($"Entity with ID {id} not found.");
            }

            _context.Set<TEntity>().Remove(entity);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Deleted entity with ID {Id}.", id);
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "An error occurred while deleting the entity with ID {Id}.",
                id
            );
            return StatusCode(500, "Internal server error");
        }
    }

    protected abstract object GetEntityId(TEntity entity);

    // A unique index rejected the row (e.g. a service title that is already taken). That is the
    // caller's mistake, not a server fault: answer 409 so the app can say why, instead of 500.
    private static bool IsDuplicateKey(DbUpdateException ex) =>
        ex.InnerException is MySqlConnector.MySqlException { ErrorCode: MySqlConnector.MySqlErrorCode.DuplicateKeyEntry };

    private ObjectResult DuplicateConflict() =>
        Conflict(new
        {
            message = $"A {typeof(TEntity).Name.ToLowerInvariant()} with the same name already exists.",
            code = "DUPLICATE",
        });
}
