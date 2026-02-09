namespace MyManyDbs.Communication.DTOs;

/// <summary>
/// DTO (Data Transfer Object) para Autor.
/// DTOs servem para transferir dados entre camadas sem expor a entidade de domínio.
/// Isso desacopla a API da estrutura interna do domínio.
/// </summary>
public class AuthorDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public string Nationality { get; set; } = string.Empty;
}

/// <summary>
/// DTO para criar um novo Autor
/// </summary>
public class CreateAuthorDto
{
    public string Name { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public string Nationality { get; set; } = string.Empty;
}

/// <summary>
/// DTO para atualizar um Autor
/// </summary>
public class UpdateAuthorDto
{
    public string? Name { get; set; }
    public DateTime? BirthDate { get; set; }
    public string? Nationality { get; set; }
}
