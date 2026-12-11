namespace CadastroPessoa.Domain.Entities;

public class Pessoa : Entity
{
    public string Nome { get; set; } = string.Empty;

    public string? Telefone { get; set; }

    public int CidadeId { get; set; }
}
