using Dapper;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;
using Uniaraxa.Infra.Context;

namespace Uniaraxa.Infra.Repositories
{
    public class InstrumentosRepository(DbContext context) : IInstrumentosRepository
    {
        public IReadOnlyList<Instrumentos> Listar()
        {
            using var connection = context.CreateConnection();
            return connection.Query<Instrumentos>("SELECT * FROM Jogo ORDER BY Id").AsList();
        }

        public Instrumentos? BuscarPorId(int id)
        {
            using var connection = context.CreateConnection();
            return connection.QuerySingleOrDefault<Instrumentos>(
                "SELECT * FROM Jogo WHERE Id = @Id", new { Id = id });
        }

        public IReadOnlyList<Instrumentos> BuscarPorCategoria(string categoria)
        {
            using var connection = context.CreateConnection();
            return connection.Query<Instrumentos>(
                "SELECT * FROM Jogo WHERE Genero = @Genero ORDER BY Id",
                new { Categoria = categoria }).AsList();
        }

        public void Adicionar(Instrumentos instrumentos)
        {
            using var connection = context.CreateConnection();
            const string sql = """
            INSERT INTO Instrumento (Nome, Codigo, Categoria, AnoFabricacao, Preco, Ativo)
            VALUES (@Nome, @Codigo, Categoria, @AnoFabricacao, @Preco, @Ativo)
            RETURNING Id
            """;
        }

        public void Atualizar(Instrumentos instrumentos)
        {
            using var connection = context.CreateConnection();
            const string sql = """
                UPDATE  Instrumento
                SET @Nome, @Codigo, Categoria, @AnoFabricacao, @Preco, @Ativo
                WHERE Id = @Id
                """;
        }

        public bool Excluir(int id)
        {
            using var connection = context.CreateConnection();
            return connection.Execute("DELETE FROM Instrumento WHERE Id = @Id", new { Id = id }) > 0;
        }
    }
}
