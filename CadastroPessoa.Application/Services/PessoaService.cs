using CadastroPessoa.Application.Interfaces;
using CadastroPessoa.Domain.Entities;
using CadastroPessoa.Domain.Interfaces;

namespace CadastroPessoa.Application.Services;

public class PessoaService : IPessoaService
{
    private readonly IPessoaRepository _pessoaRepository;
    private readonly ICidadeRepository _cidadeRepository;

    public PessoaService(
        IPessoaRepository pessoaRepository,
        ICidadeRepository cidadeRepository)
    {
        _pessoaRepository = pessoaRepository;
        _cidadeRepository = cidadeRepository;
    }

    public Task<IEnumerable<Pessoa>> ObterTodasAsync()
    {
        return _pessoaRepository.ObterTodasAsync();
    }

    public Task<Pessoa?> ObterPorIdAsync(int id)
    {
        return _pessoaRepository.ObterPorIdAsync(id);
    }

    public async Task<Pessoa> AdicionarAsync(Pessoa pessoa)
    {
        await ValidarPessoaAsync(pessoa);
        return await _pessoaRepository.AdicionarAsync(pessoa);
    }

    public async Task<bool> AtualizarAsync(Pessoa pessoa)
    {
        await ValidarPessoaAsync(pessoa);
        return await _pessoaRepository.AtualizarAsync(pessoa);
    }

    public Task<bool> RemoverAsync(int id)
    {
        return _pessoaRepository.RemoverAsync(id);
    }

    private async Task ValidarPessoaAsync(Pessoa pessoa)
    {
        if (string.IsNullOrWhiteSpace(pessoa.Nome))
            throw new ArgumentException("Nome é obrigatório");

        if (pessoa.Nome.Length > 255)
            throw new ArgumentException("Nome não pode ter mais de 255 caracteres");

        if (pessoa.Telefone != null && pessoa.Telefone.Length > 14)
            throw new ArgumentException("Telefone não pode ter mais de 14 caracteres");

        if (pessoa.CidadeId <= 0 || await _cidadeRepository.ObterPorIdAsync(pessoa.CidadeId) is null)
            throw new ArgumentException("A cidade informada não existe");
    }
}
