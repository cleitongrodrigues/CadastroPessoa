using CadastroPessoa.Application.Interfaces;
using CadastroPessoa.Domain.Entities;
using CadastroPessoa.Domain.Interfaces;

namespace CadastroPessoa.Application.Services;

public class CidadeService : ICidadeService
{
    private readonly ICidadeRepository _cidadeRepository;

    public CidadeService(ICidadeRepository cidadeRepository)
    {
        _cidadeRepository = cidadeRepository;
    }

    public Task<IEnumerable<Cidade>> ObterTodasAsync()
    {
        return _cidadeRepository.ObterTodasAsync();
    }

    public Task<Cidade?> ObterPorIdAsync(int id)
    {
        return _cidadeRepository.ObterPorIdAsync(id);
    }


    public Task<Cidade> AdicionarAsync(Cidade cidade)
    {
        ValidarCidade(cidade);
        return _cidadeRepository.AdicionarAsync(cidade);
    }

    public Task<bool> AtualizarAsync(Cidade cidade)
    {
        ValidarCidade(cidade);
        return _cidadeRepository.AtualizarAsync(cidade);
    }

    public Task<bool> RemoverAsync(int id)
    {
        return _cidadeRepository.RemoverAsync(id);
    }

    private void ValidarCidade(Cidade cidade)
    {
        if (string.IsNullOrWhiteSpace(cidade.Nome))
            throw new ArgumentException("Nome é obrigatório");

        if (cidade.Nome.Length > 255)
            throw new ArgumentException("Nome não pode ter mais de 255 caracteres");

        if (cidade.Uf != null && cidade.Uf.Length > 2)
            throw new ArgumentException("UF não pode ter mais de 2 caracteres");

    















}
}