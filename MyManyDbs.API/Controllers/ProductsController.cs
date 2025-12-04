using Microsoft.AspNetCore.Mvc;
using MyManyDbs.Application.Services;
using MyManyDbs.Communication.DTOs;

namespace MyManyDbs.API.Controllers;

/// <summary>
/// Controlador para operações com Produtos (Banco 2 - Livraria)
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ProductApplicationService _productService;

    public ProductsController(ProductApplicationService productService)
    {
        _productService = productService ?? throw new ArgumentNullException(nameof(productService));
    }

    /// <summary>
    /// Cria um novo produto
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ProductDTO), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ProductDTO>> CreateProduct(
        CreateProductDTO createProductDTO,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            var product = await _productService.CreateProductAsync(
                createProductDTO,
                cancellationToken
            );
            return CreatedAtAction(nameof(GetProductById), new { id = product.Id }, product);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Obtém um produto pelo ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ProductDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductDTO>> GetProductById(
        int id,
        CancellationToken cancellationToken = default
    )
    {
        var product = await _productService.GetProductByIdAsync(id, cancellationToken);

        if (product == null)
            return NotFound(new { message = $"Produto com ID {id} não encontrado" });

        return Ok(product);
    }

    /// <summary>
    /// Lista todos os produtos
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<ProductDTO>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ProductDTO>>> GetAllProducts(
        CancellationToken cancellationToken = default
    )
    {
        var products = await _productService.GetAllProductsAsync(cancellationToken);
        return Ok(products);
    }

    /// <summary>
    /// Atualiza um produto
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ProductDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductDTO>> UpdateProduct(
        int id,
        UpdateProductDTO updateProductDTO,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            var product = await _productService.UpdateProductAsync(
                id,
                updateProductDTO,
                cancellationToken
            );
            return Ok(product);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Deleta um produto
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteProduct(
        int id,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            await _productService.DeleteProductAsync(id, cancellationToken);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Adiciona um produto a uma loja com quantidade em estoque.
    /// Demonstra manipulação do relacionamento N:N ProductStore.
    /// </summary>
    [HttpPost("{productId}/stores")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AddProductToStore(
        int productId,
        AddProductToStoreDTO addProductDTO,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            await _productService.AddProductToStoreAsync(
                productId,
                addProductDTO,
                cancellationToken
            );
            return CreatedAtAction(nameof(GetProductById), new { id = productId }, null);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Atualiza o estoque de um produto em uma loja
    /// </summary>
    [HttpPut("{productId}/stores/{storeId}/stock")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateStock(
        int productId,
        int storeId,
        [FromBody] UpdateStockRequest request,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            await _productService.UpdateStockAsync(
                productId,
                storeId,
                request.NewQuantity,
                cancellationToken
            );
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Remove um produto de uma loja
    /// </summary>
    [HttpDelete("{productId}/stores/{storeId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveProductFromStore(
        int productId,
        int storeId,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            await _productService.RemoveProductFromStoreAsync(
                productId,
                storeId,
                cancellationToken
            );
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}

/// <summary>
/// Modelo para requisição de atualização de estoque
/// </summary>
public class UpdateStockRequest
{
    public int NewQuantity { get; set; }
}
