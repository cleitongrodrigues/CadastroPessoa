using CadastroPessoa.Domain.Entities;

namespace CadastroPessoa.Domain.Interfaces
{
    public interface ICidadeRepository
    {
        Task<IEnumerable<Cidade>> ObterTodasAsync();
        Task<Cidade?> ObterPorIdAsync(int id);
        Task<Cidade> AdicionarAsync(Cidade cidade);
        Task<bool> AtualizarAsync(Cidade cidade);
        Task<bool> RemoverAsync(int id);
    }
}
