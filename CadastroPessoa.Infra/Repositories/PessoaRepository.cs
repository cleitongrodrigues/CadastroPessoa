using CadastroPessoa.Domain.Entities;
using CadastroPessoa.Domain.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace CadastroPessoa.Infra.Repositories;

public class PessoaRepository : IPessoaRepository
{
    private readonly string _connectionString;

    public PessoaRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("A connection string 'DefaultConnection' não foi configurada.");
    }

    public async Task<IEnumerable<Pessoa>> ObterTodasAsync()
    {
        var sql = @"
            SELECT ID, Nome, Telefone
            FROM Pessoas;
        ";

        using var connection = new SqlConnection(_connectionString);
        var pessoas = await connection.QueryAsync<Pessoa>(sql);

        return pessoas;
    }

    public async Task<Pessoa?> ObterPorIdAsync(int id)
    {
        var sql = @"
            SELECT ID, Nome, Telefone
            FROM Pessoas
            WHERE ID = @Id;
        ";

        using var connection = new SqlConnection(_connectionString);
        var pessoa = await connection.QueryFirstOrDefaultAsync<Pessoa>(sql, new { Id = id });

        return pessoa;
    }

    public async Task<Pessoa> AdicionarAsync(Pessoa pessoa)
    {
        var sql = @"
            INSERT INTO Pessoas (Nome, Telefone)
            VALUES (@Nome, @Telefone);

            SELECT CAST(SCOPE_IDENTITY() AS int);
        ";

        using var connection = new SqlConnection(_connectionString);
        var id = await connection.QuerySingleAsync<int>(sql, pessoa);

        pessoa.Id = id;

        return pessoa;
    }

    public async Task<bool> AtualizarAsync(Pessoa pessoa)
    {
        var sql = @"
            UPDATE Pessoas
            SET Nome = @Nome,
                Telefone = @Telefone
            WHERE ID = @Id;
        ";

        using var connection = new SqlConnection(_connectionString);
        var linhasAfetadas = await connection.ExecuteAsync(sql, pessoa);
        var pessoaAtualizada = linhasAfetadas > 0;

        return pessoaAtualizada;
    }

    public async Task<bool> RemoverAsync(int id)
    {
        var sql = @"
            DELETE FROM Pessoas
            WHERE ID = @Id;
        ";

        using var connection = new SqlConnection(_connectionString);
        var linhasAfetadas = await connection.ExecuteAsync(sql, new { Id = id });
        var pessoaRemovida = linhasAfetadas > 0;

        return pessoaRemovida;
    }
}
