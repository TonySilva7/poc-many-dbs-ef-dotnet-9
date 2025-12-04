namespace MyManyDbs.Domain.Entities;

/// <summary>
/// Entidade de mapeamento explícito para o relacionamento N:N entre Livro e Autor.
/// 
/// Em relacionamentos N:N (muitos-para-muitos), o banco de dados cria uma tabela de junção
/// para conectar as duas entidades. Ao invés de deixar o Entity Framework criar essa tabela
/// implicitamente, criamos uma entidade explícita que nos permite armazenar dados adicionais
/// sobre o relacionamento (como a ordem dos autores no livro).
/// 
/// QUANDO USAR MAPEAMENTO EXPLÍCITO:
/// - Quando você precisa armazenar dados adicionais sobre o relacionamento
/// - Quando você quer mais controle sobre a tabela de junção
/// - Quando a lógica de negócio exige informações extras sobre a associação
/// </summary>
public class BookAuthor
{
    /// <summary>
    /// Identificador único da associação
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Chave estrangeira para o livro
    /// </summary>
    public int BookId { get; set; }

    /// <summary>
    /// Chave estrangeira para o autor
    /// </summary>
    public int AuthorId { get; set; }

    /// <summary>
    /// Ordem de aparição do autor no livro (para citar qual é o primeiro, segundo autor, etc)
    /// Este é um exemplo de dado adicional armazenado na tabela de junção.
    /// </summary>
    public int AuthorOrder { get; set; }

    /// <summary>
    /// Referência de navegação para o livro
    /// Permite acessar as propriedades do livro a partir desta entidade
    /// </summary>
    public Book Book { get; set; } = null!;

    /// <summary>
    /// Referência de navegação para o autor
    /// Permite acessar as propriedades do autor a partir desta entidade
    /// </summary>
    public Author Author { get; set; } = null!;

    /// <summary>
    /// Data de criação da associação
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
