using MyManyDbs.Communication.DTOs;
using MyManyDbs.Domain.Entities;
using MyManyDbs.Infra.Data.UnitOfWork;

namespace MyManyDbs.Application.Services;

/// <summary>
/// Serviço de aplicação para operações com Autores (Banco 1 - Biblioteca)
/// </summary>
public class AuthorApplicationService
{
    private readonly IUnitOfWork _unitOfWork;

    public AuthorApplicationService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    /// <summary>
    /// Cria um novo autor
    /// </summary>
    public async Task<AuthorDTO> CreateAuthorAsync(
        CreateAuthorDTO createAuthorDTO,
        CancellationToken cancellationToken = default
    )
    {
        if (string.IsNullOrWhiteSpace(createAuthorDTO.Name))
            throw new ArgumentException(
                "Nome do autor é obrigatório",
                nameof(createAuthorDTO.Name)
            );

        var author = new Author
        {
            Name = createAuthorDTO.Name,
            BirthDate = createAuthorDTO.BirthDate,
            Nationality = createAuthorDTO.Nationality,
            CreatedAt = DateTime.UtcNow,
        };

        _unitOfWork.Authors.Add(author);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDTO(author);
    }

    /// <summary>
    /// Obtém um autor pelo ID
    /// </summary>
    public async Task<AuthorDTO?> GetAuthorByIdAsync(
        int id,
        CancellationToken cancellationToken = default
    )
    {
        var author = await _unitOfWork.Authors.GetByIdAsync(id, cancellationToken);
        return author != null ? MapToDTO(author) : null;
    }

    /// <summary>
    /// Obtém todos os autores
    /// </summary>
    public List<AuthorDTO> GetAllAuthors()
    {
        return _unitOfWork.Authors.GetAll().Select(MapToDTO).ToList();
    }

    /// <summary>
    /// Atualiza um autor
    /// </summary>
    public async Task<AuthorDTO> UpdateAuthorAsync(
        int id,
        UpdateAuthorDTO updateAuthorDTO,
        CancellationToken cancellationToken = default
    )
    {
        var author = await _unitOfWork.Authors.GetByIdAsync(id, cancellationToken);

        if (author == null)
            throw new KeyNotFoundException($"Autor com ID {id} não encontrado");

        if (!string.IsNullOrWhiteSpace(updateAuthorDTO.Name))
            author.Name = updateAuthorDTO.Name;

        if (updateAuthorDTO.BirthDate.HasValue)
            author.BirthDate = updateAuthorDTO.BirthDate.Value;

        if (!string.IsNullOrWhiteSpace(updateAuthorDTO.Nationality))
            author.Nationality = updateAuthorDTO.Nationality;

        author.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Authors.Update(author);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDTO(author);
    }

    /// <summary>
    /// Deleta um autor (e todos os seus relacionamentos com livros)
    /// </summary>
    public async Task DeleteAuthorAsync(int id, CancellationToken cancellationToken = default)
    {
        var author = await _unitOfWork.Authors.GetByIdAsync(id, cancellationToken);

        if (author == null)
            throw new KeyNotFoundException($"Autor com ID {id} não encontrado");

        // Remove todos os relacionamentos deste autor com livros
        var bookAuthors = _unitOfWork.BookAuthors.GetAll().Where(ba => ba.AuthorId == id).ToList();

        _unitOfWork.BookAuthors.RemoveRange(bookAuthors);

        // Remove o autor
        _unitOfWork.Authors.Remove(author);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Mapeia entidade Author para AuthorDTO
    /// </summary>
    private static AuthorDTO MapToDTO(Author author)
    {
        return new AuthorDTO
        {
            Id = author.Id,
            Name = author.Name,
            BirthDate = author.BirthDate,
            Nationality = author.Nationality,
        };
    }
}
