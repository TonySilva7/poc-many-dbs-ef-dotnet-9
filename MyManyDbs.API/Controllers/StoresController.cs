using Microsoft.AspNetCore.Mvc;
using MyManyDbs.Application.Services;
using MyManyDbs.Communication.DTOs;

namespace MyManyDbs.API.Controllers;

/// <summary>
/// Controlador para operações com Lojas (Banco 2 - Livraria)
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class StoresController : ControllerBase
{
    private readonly StoreApplicationService _storeService;

    public StoresController(StoreApplicationService storeService)
    {
        _storeService = storeService ?? throw new ArgumentNullException(nameof(storeService));
    }

    /// <summary>
    /// Cria uma nova loja
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(StoreDTO), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<StoreDTO>> CreateStore(
        CreateStoreDTO createStoreDTO,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            var store = await _storeService.CreateStoreAsync(createStoreDTO, cancellationToken);
            return CreatedAtAction(nameof(GetStoreById), new { id = store.Id }, store);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Obtém uma loja pelo ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(StoreDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StoreDTO>> GetStoreById(
        int id,
        CancellationToken cancellationToken = default
    )
    {
        var store = await _storeService.GetStoreByIdAsync(id, cancellationToken);

        if (store == null)
            return NotFound(new { message = $"Loja com ID {id} não encontrada" });

        return Ok(store);
    }

    /// <summary>
    /// Lista todas as lojas
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<StoreDTO>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<StoreDTO>>> GetAllStores(
        CancellationToken cancellationToken = default
    )
    {
        var stores = await _storeService.GetAllStoresAsync(cancellationToken);
        return Ok(stores);
    }

    /// <summary>
    /// Atualiza uma loja
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(StoreDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StoreDTO>> UpdateStore(
        int id,
        UpdateStoreDTO updateStoreDTO,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            var store = await _storeService.UpdateStoreAsync(id, updateStoreDTO, cancellationToken);
            return Ok(store);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Deleta uma loja
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteStore(
        int id,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            await _storeService.DeleteStoreAsync(id, cancellationToken);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}
