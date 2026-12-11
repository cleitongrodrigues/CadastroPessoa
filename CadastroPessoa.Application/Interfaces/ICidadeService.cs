using CadastroPessoa.Domain.Entities;

using System.Collections;

namespace CadastroPessoa.Application.Interfaces
{
    public interface ICidadeService
    {
        Task<IEnumerable<Cidade>> ObterTodasAsync();
        Task<Cidade?> ObterPorIdAsync(int id);
        Task<Cidade> AdicionarAsync(Cidade cidade);
        Task<bool> AtualizarAsync(Cidade Cidade);
        Task<bool> RemoverAsync(int id);
    }
}
