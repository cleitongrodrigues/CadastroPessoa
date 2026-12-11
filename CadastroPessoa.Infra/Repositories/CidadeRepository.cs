using CadastroPessoa.Domain.Entities;
using CadastroPessoa.Domain.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace CadastroPessoa.Infra.Repositories
{
    public class CidadeRepository : ICidadeRepository
    {
        private readonly string _connectionString;

        public CidadeRepository (IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("A connection string 'DefaultConnection' não foi configurada.");
        }

        public async Task<IEnumerable<Cidade>> ObterTodasAsync()
        {
            var sql = @"
                SELECT ID, Nome, Uf
                FROM Cidades;
            ";

            using var connection = new SqlConnection(_connectionString);
            var cidades = await connection.QueryAsync<Cidade>(sql);

            return cidades;
        }

        public async Task<Cidade?> ObterPorIdAsync(int id)
        {
            var sql = @"
                SELECT ID, Nome, Uf
                FROM Cidades
                WHERE ID = @Id;
            ";

            using var connection = new SqlConnection(_connectionString);
            var cidade = await connection.QueryFirstOrDefaultAsync<Cidade>(sql, new { Id = id });

            return cidade;
        }

        public async Task<Cidade> AdicionarAsync(Cidade cidade)
        {
            var sql = @"
                INSERT INTO Cidades (Nome, Uf)
                VALUES (@Nome, @Uf);
                SELECT CAST(SCOPE_IDENTITY() AS int);
            ";

            using var connection = new SqlConnection(_connectionString);
            var id = await connection.QuerySingleAsync<int>(sql, cidade);
            cidade.Id = id;

            return cidade;
        }

        public async Task<bool> AtualizarAsync(Cidade cidade)
        {
            var sql = @"
                UPDATE Cidades
                SET Nome = @Nome, Uf = @Uf
                WHERE ID = @Id;
            ";
            using var connection = new SqlConnection(_connectionString);
            var linhasAfetadas = await connection.ExecuteAsync(sql, cidade);
            var pessoaAtualizada = linhasAfetadas > 0;

            return pessoaAtualizada;
        }

        public async Task<bool> RemoverAsync(int id)
        {
            var sql = @"
                DELETE FROM Cidades
                WHERE ID = @Id;
            ";
            using var connection = new SqlConnection(_connectionString);
            var linhasAfetadas = await connection.ExecuteAsync(sql, new { Id = id });
            var cidadeRemovida = linhasAfetadas > 0;

            return cidadeRemovida;
        }

    }
}
