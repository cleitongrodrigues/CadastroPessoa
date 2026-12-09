using CadastroPessoa.Domain.Entities;

namespace CadastroPessoa.Domain.Interfaces;

public interface IPessoaRepository
{
    Task<IEnumerable<Pessoa>> ObterTodasAsync();
    Task<Pessoa?> ObterPorIdAsync(int id);
    Task<Pessoa> AdicionarAsync(Pessoa pessoa);
    Task<bool> AtualizarAsync(Pessoa pessoa);
    Task<bool> RemoverAsync(int id);
}
