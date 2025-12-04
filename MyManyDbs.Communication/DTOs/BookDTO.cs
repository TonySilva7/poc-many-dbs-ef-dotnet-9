namespace MyManyDbs.Communication.DTOs;

/// <summary>
/// DTO para Livro com informações completas
/// </summary>
public class BookDTO
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int PublicationYear { get; set; }
    public int Pages { get; set; }
    
    /// <summary>
    /// Lista de autores do livro (inclui a ordem)
    /// </summary>
    public ICollection<BookAuthorDTO> Authors { get; set; } = new List<BookAuthorDTO>();
}

/// <summary>
/// DTO para criar um novo Livro
/// </summary>
public class CreateBookDTO
{
    public string Title { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int PublicationYear { get; set; }
    public int Pages { get; set; }
}

/// <summary>
/// DTO para atualizar um Livro
/// </summary>
public class UpdateBookDTO
{
    public string? Title { get; set; }
    public string? ISBN { get; set; }
    public string? Description { get; set; }
    public int? PublicationYear { get; set; }
    public int? Pages { get; set; }
}

/// <summary>
/// DTO para o relacionamento entre Livro e Autor
/// Inclui informações do autor e sua ordem no livro
/// </summary>
public class BookAuthorDTO
{
    public int AuthorId { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public int AuthorOrder { get; set; }
}

/// <summary>
/// DTO para adicionar um autor a um livro
/// </summary>
public class AddAuthorToBookDTO
{
    public int AuthorId { get; set; }
    public int AuthorOrder { get; set; }
}
