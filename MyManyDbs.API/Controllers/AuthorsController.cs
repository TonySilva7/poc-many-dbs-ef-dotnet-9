using Microsoft.AspNetCore.Mvc;
using MyManyDbs.Application.Services;
using MyManyDbs.Communication.DTOs;

namespace MyManyDbs.API.Controllers;

/// <summary>
/// Controlador para operações com Autores (Banco 1 - Biblioteca)
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuthorsController : ControllerBase
{
    private readonly AuthorApplicationService _authorService;

    public AuthorsController(AuthorApplicationService authorService)
    {
        _authorService = authorService ?? throw new ArgumentNullException(nameof(authorService));
    }

    /// <summary>
    /// Cria um novo autor
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(AuthorDTO), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AuthorDTO>> CreateAuthor(
        CreateAuthorDTO createAuthorDTO,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            var author = await _authorService.CreateAuthorAsync(createAuthorDTO, cancellationToken);
            return CreatedAtAction(nameof(GetAuthorById), new { id = author.Id }, author);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Obtém um autor pelo ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(AuthorDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AuthorDTO>> GetAuthorById(
        int id,
        CancellationToken cancellationToken = default
    )
    {
        var author = await _authorService.GetAuthorByIdAsync(id, cancellationToken);

        if (author == null)
            return NotFound(new { message = $"Autor com ID {id} não encontrado" });

        return Ok(author);
    }

    /// <summary>
    /// Lista todos os autores
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<AuthorDTO>), StatusCodes.Status200OK)]
    public ActionResult<List<AuthorDTO>> GetAllAuthors()
    {
        var authors = _authorService.GetAllAuthors();
        return Ok(authors);
    }

    /// <summary>
    /// Atualiza um autor
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(AuthorDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AuthorDTO>> UpdateAuthor(
        int id,
        UpdateAuthorDTO updateAuthorDTO,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            var author = await _authorService.UpdateAuthorAsync(
                id,
                updateAuthorDTO,
                cancellationToken
            );
            return Ok(author);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Deleta um autor
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAuthor(
        int id,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            await _authorService.DeleteAuthorAsync(id, cancellationToken);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}
