using Microsoft.EntityFrameworkCore;
using MyManyDbs.Communication.DTOs;
using MyManyDbs.Domain.Entities;
using MyManyDbs.Infra.Data.UnitOfWork;

namespace MyManyDbs.Application.Services;

/// <summary>
/// Serviço de aplicação para operações com Livros.
///
/// CAMADA DE APLICAÇÃO:
/// - Orquestra chamadas ao repositório (acesso a dados)
/// - Aplica regras de negócio
/// - Converte entidades de domínio para DTOs
/// - Trata exceções e validações
/// - Registra auditorias quando necessário
///
/// Neste exemplo educativo, o serviço é simples,
/// mas em aplicações reais pode conter lógica mais complexa.
/// </summary>
public class BookApplicationService
{
    /// <summary>
    /// Unit of Work que centraliza acesso aos repositórios
    /// </summary>
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>
    /// Construtor que injeta o Unit of Work via DI
    /// </summary>
    public BookApplicationService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    /// <summary>
    /// Cria um novo livro no banco de dados.
    ///
    /// FLUXO:
    /// 1. Recebe DTO com dados do livro
    /// 2. Cria entidade de domínio
    /// 3. Adiciona ao repositório (em memória)
    /// 4. Salva no banco via Unit of Work
    /// 5. Retorna DTO do livro criado
    /// </summary>
    public async Task<BookDTO> CreateBookAsync(
        CreateBookDTO createBookDTO,
        CancellationToken cancellationToken = default
    )
    {
        // Validações de negócio
        if (string.IsNullOrWhiteSpace(createBookDTO.Title))
            throw new ArgumentException(
                "Título do livro é obrigatório",
                nameof(createBookDTO.Title)
            );

        if (
            createBookDTO.PublicationYear < 1000
            || createBookDTO.PublicationYear > DateTime.UtcNow.Year
        )
            throw new ArgumentException(
                "Ano de publicação inválido",
                nameof(createBookDTO.PublicationYear)
            );

        // Verifica se livro com mesmo ISBN já existe
        bool existsBook = await _unitOfWork
            .Books.GetAll()
            .AnyAsync(b => b.ISBN == createBookDTO.ISBN, cancellationToken);

        if (existsBook)
            throw new InvalidOperationException(
                $"Já existe um livro com ISBN {createBookDTO.ISBN}"
            );

        // Cria a entidade de domínio a partir do DTO
        var book = new Book
        {
            Title = createBookDTO.Title,
            ISBN = createBookDTO.ISBN,
            Description = createBookDTO.Description,
            PublicationYear = createBookDTO.PublicationYear,
            Pages = createBookDTO.Pages,
            CreatedAt = DateTime.UtcNow,
        };

        // Adiciona ao repositório
        _unitOfWork.Books.Add(book);

        // Persiste no banco de dados
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Retorna o livro criado como DTO
        return MapToDTO(book);
    }

    /// <summary>
    /// Obtém um livro pelo ID com todos os seus autores.
    /// </summary>
    public async Task<BookDTO?> GetBookByIdAsync(
        int id,
        CancellationToken cancellationToken = default
    )
    {
        var book = await _unitOfWork.Books.GetByIdAsync(id, cancellationToken);

        if (book == null)
            return null;

        // Carrega os autores do livro
        var bookAuthors = _unitOfWork
            .BookAuthors.GetAll()
            .Where(ba => ba.BookId == id)
            .OrderBy(ba => ba.AuthorOrder)
            .ToList();

        var bookDTO = MapToDTO(book);

        // Mapeia autores
        foreach (var ba in bookAuthors)
        {
            var author = await _unitOfWork.Authors.GetByIdAsync(ba.AuthorId, cancellationToken);
            if (author != null)
            {
                bookDTO.Authors.Add(
                    new BookAuthorDTO
                    {
                        AuthorId = author.Id,
                        AuthorName = author.Name,
                        AuthorOrder = ba.AuthorOrder,
                    }
                );
            }
        }

        return bookDTO;
    }

    /// <summary>
    /// Obtém todos os livros
    /// </summary>
    public async Task<List<BookDTO>> GetAllBooksAsync(CancellationToken cancellationToken = default)
    {
        var books = _unitOfWork.Books.GetAll().ToList();
        var result = new List<BookDTO>();

        foreach (var book in books)
        {
            var bookDTO = await GetBookByIdAsync(book.Id, cancellationToken);
            if (bookDTO != null)
                result.Add(bookDTO);
        }

        return result;
    }

    /// <summary>
    /// Atualiza um livro existente
    /// </summary>
    public async Task<BookDTO> UpdateBookAsync(
        int id,
        UpdateBookDTO updateBookDTO,
        CancellationToken cancellationToken = default
    )
    {
        var book = await _unitOfWork.Books.GetByIdAsync(id, cancellationToken);

        if (book == null)
            throw new KeyNotFoundException($"Livro com ID {id} não encontrado");

        // Atualiza apenas as propriedades fornecidas
        if (!string.IsNullOrWhiteSpace(updateBookDTO.Title))
            book.Title = updateBookDTO.Title;

        if (!string.IsNullOrWhiteSpace(updateBookDTO.ISBN))
            book.ISBN = updateBookDTO.ISBN;

        if (!string.IsNullOrWhiteSpace(updateBookDTO.Description))
            book.Description = updateBookDTO.Description;

        if (updateBookDTO.PublicationYear.HasValue)
            book.PublicationYear = updateBookDTO.PublicationYear.Value;

        if (updateBookDTO.Pages.HasValue)
            book.Pages = updateBookDTO.Pages.Value;

        book.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Books.Update(book);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetBookByIdAsync(id, cancellationToken) ?? MapToDTO(book);
    }

    /// <summary>
    /// Deleta um livro e todos os seus relacionamentos
    /// </summary>
    public async Task DeleteBookAsync(int id, CancellationToken cancellationToken = default)
    {
        var book = await _unitOfWork.Books.GetByIdAsync(id, cancellationToken);

        if (book == null)
            throw new KeyNotFoundException($"Livro com ID {id} não encontrado");

        // Remove todos os relacionamentos BookAuthor deste livro
        var bookAuthors = _unitOfWork.BookAuthors.GetAll().Where(ba => ba.BookId == id).ToList();

        _unitOfWork.BookAuthors.RemoveRange(bookAuthors);

        // Remove o livro
        _unitOfWork.Books.Remove(book);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Adiciona um autor a um livro existente.
    /// Este é um exemplo de operação envolvendo o relacionamento N:N.
    /// </summary>
    public async Task AddAuthorToBookAsync(
        int bookId,
        AddAuthorToBookDTO addAuthorDTO,
        CancellationToken cancellationToken = default
    )
    {
        var book = await _unitOfWork.Books.GetByIdAsync(bookId, cancellationToken);
        if (book == null)
            throw new KeyNotFoundException($"Livro com ID {bookId} não encontrado");

        var author = await _unitOfWork.Authors.GetByIdAsync(
            addAuthorDTO.AuthorId,
            cancellationToken
        );
        if (author == null)
            throw new KeyNotFoundException($"Autor com ID {addAuthorDTO.AuthorId} não encontrado");

        // Verifica se a associação já existe
        bool exists = _unitOfWork
            .BookAuthors.GetAll()
            .Any(ba => ba.BookId == bookId && ba.AuthorId == addAuthorDTO.AuthorId);

        if (exists)
            throw new InvalidOperationException($"Este autor já está associado a este livro");

        // Cria o relacionamento N:N
        var bookAuthor = new BookAuthor
        {
            BookId = bookId,
            AuthorId = addAuthorDTO.AuthorId,
            AuthorOrder = addAuthorDTO.AuthorOrder,
            CreatedAt = DateTime.UtcNow,
        };

        _unitOfWork.BookAuthors.Add(bookAuthor);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Remove um autor de um livro
    /// </summary>
    public async Task RemoveAuthorFromBookAsync(
        int bookId,
        int authorId,
        CancellationToken cancellationToken = default
    )
    {
        var bookAuthor = _unitOfWork
            .BookAuthors.GetAll()
            .FirstOrDefault(ba => ba.BookId == bookId && ba.AuthorId == authorId);

        if (bookAuthor == null)
            throw new KeyNotFoundException($"Autor não está associado a este livro");

        _unitOfWork.BookAuthors.Remove(bookAuthor);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Mapeia entidade Book para BookDTO
    /// </summary>
    private static BookDTO MapToDTO(Book book)
    {
        return new BookDTO
        {
            Id = book.Id,
            Title = book.Title,
            ISBN = book.ISBN,
            Description = book.Description,
            PublicationYear = book.PublicationYear,
            Pages = book.Pages,
            Authors = new List<BookAuthorDTO>(),
        };
    }
}
