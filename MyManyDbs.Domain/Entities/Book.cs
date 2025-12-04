namespace MyManyDbs.Domain.Entities;

/// <summary>
/// Entidade de domínio para Livro (Biblioteca).
/// Um livro pode ter vários autores e um autor pode ter vários livros.
/// </summary>
public class Book
{
    /// <summary>
    /// Identificador único do livro
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Título do livro
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// ISBN do livro (International Standard Book Number)
    /// </summary>
    public string ISBN { get; set; } = string.Empty;

    /// <summary>
    /// Descrição do conteúdo do livro
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Ano de publicação
    /// </summary>
    public int PublicationYear { get; set; }

    /// <summary>
    /// Número de páginas
    /// </summary>
    public int Pages { get; set; }

    /// <summary>
    /// Coleção de relacionamentos N:N com autores.
    /// Esta propriedade representa todos os autores que escreveram este livro.
    /// </summary>
    public ICollection<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();

    /// <summary>
    /// Data de criação do registro
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Data da última modificação
    /// </summary>
    public DateTime? UpdatedAt { get; set; }
}
