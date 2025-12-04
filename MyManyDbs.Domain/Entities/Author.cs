namespace MyManyDbs.Domain.Entities;

/// <summary>
/// Entidade de domínio para Autor.
/// Um autor pode ter vários livros e um livro pode ter vários autores.
/// </summary>
public class Author
{
    /// <summary>
    /// Identificador único do autor
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Nome completo do autor
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Data de nascimento do autor
    /// </summary>
    public DateTime BirthDate { get; set; }

    /// <summary>
    /// Nacionalidade do autor
    /// </summary>
    public string Nationality { get; set; } = string.Empty;

    /// <summary>
    /// Coleção de relacionamentos N:N com livros.
    /// Esta propriedade representa todos os livros que este autor escreveu.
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
