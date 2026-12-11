using CadastroPessoa.Application.Interfaces;
using CadastroPessoa.Domain.Entities;
using CadastroPessoa.Domain.Interfaces;

namespace CadastroPessoa.Application.Services;

public class PessoaService : IPessoaService
{
    private readonly IPessoaRepository _pessoaRepository;

    public PessoaService(IPessoaRepository pessoaRepository)
    {
        _pessoaRepository = pessoaRepository;
    }

    public Task<IEnumerable<Pessoa>> ObterTodasAsync()
    {
        return _pessoaRepository.ObterTodasAsync();
    }

    public Task<Pessoa?> ObterPorIdAsync(int id)
    {
        return _pessoaRepository.ObterPorIdAsync(id);
    }

    public Task<Pessoa> AdicionarAsync(Pessoa pessoa)
    {
        ValidarPessoa(pessoa);
        return _pessoaRepository.AdicionarAsync(pessoa);
    }

    public Task<bool> AtualizarAsync(Pessoa pessoa)
    {
        ValidarPessoa(pessoa);
        return _pessoaRepository.AtualizarAsync(pessoa);
    }

    public Task<bool> RemoverAsync(int id)
    {
        return _pessoaRepository.RemoverAsync(id);
    }

    private void ValidarPessoa(Pessoa pessoa)
    {
        if (string.IsNullOrWhiteSpace(pessoa.Nome))
            throw new ArgumentException("Nome é obrigatório");

        if (pessoa.Nome.Length > 255)
            throw new ArgumentException("Nome não pode ter mais de 255 caracteres");

        if (pessoa.Telefone != null && pessoa.Telefone.Length > 14)
            throw new ArgumentException("Telefone não pode ter mais de 14 caracteres");
    }
}
