using Microsoft.AspNetCore.Mvc;
using MyManyDbs.Application.Services;
using MyManyDbs.Communication.DTOs;

namespace MyManyDbs.API.Controllers;

/// <summary>
/// Controlador para operações com Livros.
///
/// CAMADA API (Presentation):
/// - Recebe requisições HTTP
/// - Valida dados de entrada
/// - Chama serviços de aplicação
/// - Retorna respostas HTTP com DTOs
///
/// ROTAS:
/// POST   /api/books              - Criar livro
/// GET    /api/books              - Listar todos
/// GET    /api/books/{id}         - Obter um livro
/// PUT    /api/books/{id}         - Atualizar livro
/// DELETE /api/books/{id}         - Deletar livro
/// POST   /api/books/{id}/authors - Adicionar autor ao livro
/// DELETE /api/books/{id}/authors/{authorId} - Remover autor
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly BookApplicationService _bookService;

    /// <summary>
    /// Construtor que injeta o serviço de livros
    /// </summary>
    public BooksController(BookApplicationService bookService)
    {
        _bookService = bookService ?? throw new ArgumentNullException(nameof(bookService));
    }

    /// <summary>
    /// Cria um novo livro
    ///
    /// Exemplo de requisição:
    /// POST /api/books
    /// Content-Type: application/json
    /// {
    ///   "title": "Clean Code",
    ///   "isbn": "978-0132350884",
    ///   "description": "A Handbook of Agile Software Craftsmanship",
    ///   "publicationYear": 2008,
    ///   "pages": 464
    /// }
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(BookDTO), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<BookDTO>> CreateBook(
        CreateBookDTO createBookDTO,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            var book = await _bookService.CreateBookAsync(createBookDTO, cancellationToken);
            return CreatedAtAction(nameof(GetBookById), new { id = book.Id }, book);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Obtém um livro pelo ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(BookDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BookDTO>> GetBookById(
        int id,
        CancellationToken cancellationToken = default
    )
    {
        var book = await _bookService.GetBookByIdAsync(id, cancellationToken);

        if (book == null)
            return NotFound(new { message = $"Livro com ID {id} não encontrado" });

        return Ok(book);
    }

    /// <summary>
    /// Lista todos os livros
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<BookDTO>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<BookDTO>>> GetAllBooks(
        CancellationToken cancellationToken = default
    )
    {
        var books = await _bookService.GetAllBooksAsync(cancellationToken);
        return Ok(books);
    }

    /// <summary>
    /// Atualiza um livro existente
    ///
    /// Exemplo de requisição:
    /// PUT /api/books/1
    /// Content-Type: application/json
    /// {
    ///   "title": "Clean Code - Editado",
    ///   "pages": 500
    /// }
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(BookDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<BookDTO>> UpdateBook(
        int id,
        UpdateBookDTO updateBookDTO,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            var book = await _bookService.UpdateBookAsync(id, updateBookDTO, cancellationToken);
            return Ok(book);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Deleta um livro e todos os seus relacionamentos
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteBook(
        int id,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            await _bookService.DeleteBookAsync(id, cancellationToken);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Adiciona um autor a um livro.
    /// Este endpoint demonstra a manipulação do relacionamento N:N.
    ///
    /// Exemplo de requisição:
    /// POST /api/books/1/authors
    /// Content-Type: application/json
    /// {
    ///   "authorId": 5,
    ///   "authorOrder": 1
    /// }
    /// </summary>
    [HttpPost("{bookId}/authors")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AddAuthorToBook(
        int bookId,
        AddAuthorToBookDTO addAuthorDTO,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            await _bookService.AddAuthorToBookAsync(bookId, addAuthorDTO, cancellationToken);
            return CreatedAtAction(nameof(GetBookById), new { id = bookId }, null);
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
    /// Remove um autor de um livro
    /// </summary>
    [HttpDelete("{bookId}/authors/{authorId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveAuthorFromBook(
        int bookId,
        int authorId,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            await _bookService.RemoveAuthorFromBookAsync(bookId, authorId, cancellationToken);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}
