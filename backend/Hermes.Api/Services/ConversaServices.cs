using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Npgsql;
using System.Security.Cryptography;
using Hermes.Api.Contexto;

namespace Hermes.Api.Services
{

    public record ConversaResumo(int Id, string Titulo, string Provedor, string Modelo);
    public record MensagemResumo(string Papel, string Conteudo, long? Id);
    public record ModeloConversa(string Provedor, string Modelo);
    public class ConversaServices
    {
        public int? IdConversa { get; set; }
        private readonly NpgsqlDataSource banco;
        private readonly ChaveServices cripto;
        private readonly ConfigMemoria config;


        public ConversaServices(NpgsqlDataSource banco, ChaveServices cripto, ConfigMemoria config)
        {
            this.banco = banco;
            this.cripto = cripto;
            this.config = config;
        }
        public async Task<int> CriarConversa(string titulo, string email, string modelo, string provedor)
        {
            await using var conn = await banco.OpenConnectionAsync();
            var sqlBusca = @"INSERT INTO conversas (usuario_id, titulo, provedor, modelo)
                 SELECT id, @titulo, @provedor, @modelo
                 FROM usuarios
                 WHERE email = @email
                 RETURNING id";
            await using var comando = new NpgsqlCommand(sqlBusca, conn);
            comando.Parameters.AddWithValue("email", email);
            comando.Parameters.AddWithValue("modelo", modelo);
            comando.Parameters.AddWithValue("provedor", provedor);
            comando.Parameters.AddWithValue("titulo", cripto.CriptografarChave(titulo));

            int id_gerado = (int)(await comando.ExecuteScalarAsync())!;

            return id_gerado;
        }
        public async Task<bool> SalvarTitulo(string titulo, string email, int idConversa)
        {
            await using var conn = await banco.OpenConnectionAsync();
            var sqlBusca = @"UPDATE conversas c
                    SET titulo = @titulo
                    FROM usuarios u
                    WHERE c.id = @id
                    AND u.id = c.usuario_id
                    AND u.email = @email;";
            await using var comando = new NpgsqlCommand(sqlBusca, conn);
            comando.Parameters.AddWithValue("email", email);
            comando.Parameters.AddWithValue("id", idConversa);
            comando.Parameters.AddWithValue("titulo", cripto.CriptografarChave(titulo));

            int linhas = await comando.ExecuteNonQueryAsync();
            return linhas > 0;
        }
        public async Task<bool> DeletarConversa(int idConversa, string email)
        {
            await using var conn = await banco.OpenConnectionAsync();
            var sql = @"DELETE FROM conversas
                WHERE id = @id
                AND usuario_id = (SELECT id FROM usuarios WHERE email = @email)";
            await using var comando = new NpgsqlCommand(sql, conn);
            comando.Parameters.AddWithValue("id", idConversa);
            comando.Parameters.AddWithValue("email", email);

            int linhasApagadas = await comando.ExecuteNonQueryAsync();
            return linhasApagadas > 0;
        }
        public async Task SalvarMensagem(int conversa_id, string papel, string conteudo)
        {
            await using var conn = await banco.OpenConnectionAsync();
            var sql = @"INSERT INTO mensagens (conversa_id, papel, conteudo)
                        VALUES (@conversa_id, @papel, @conteudo);
                        UPDATE conversas SET atualizado_em = now() 
                        WHERE id = @conversa_id";
            await using var comando = new NpgsqlCommand(sql, conn);

            comando.Parameters.AddWithValue("conversa_id", conversa_id);
            comando.Parameters.AddWithValue("papel", papel);
            comando.Parameters.AddWithValue("conteudo", cripto.CriptografarChave(conteudo));

            await comando.ExecuteNonQueryAsync();
        }
        public async Task<List<ConversaResumo>> ListarHistorico(string email)
        {
            await using var conn = await banco.OpenConnectionAsync();
            var sql = @"SELECT c.id, c.titulo, c.provedor, c.modelo
            FROM conversas c
            JOIN usuarios u ON u.id = c.usuario_id
            WHERE u.email = @email
            ORDER BY c.atualizado_em DESC";
            await using var comando = new NpgsqlCommand(sql, conn);

            comando.Parameters.AddWithValue("email", email);

            var lista = new List<ConversaResumo>();
            await using var leitor = await comando.ExecuteReaderAsync();

            while (await leitor.ReadAsync())
            {
                var id = leitor.GetInt32(0);
                var titulo = leitor.GetString(1);
                var provedor = leitor.IsDBNull(2) ? "Outros" : leitor.GetString(2);
                var titloDescriptografado = cripto.DescriptografarChave(titulo);
                var modelo = leitor.IsDBNull(3) ? "" : leitor.GetString(3);
                lista.Add(new ConversaResumo(id, titloDescriptografado, provedor, modelo));
            }

            return lista;
        }
        public async Task<List<MensagemResumo>> ListarMensagens(int conversa_id)
        {
            await using var conn = await banco.OpenConnectionAsync();
            var sql = @$"SELECT papel, conteudo
                        FROM (
                            SELECT papel, conteudo, criado_em
                            FROM mensagens
                            WHERE conversa_id = @id
                            ORDER BY criado_em DESC
                            LIMIT {config.MensagensRecentes}
                        ) AS recentes
                        ORDER BY criado_em";
            await using var comando = new NpgsqlCommand(sql, conn);

            comando.Parameters.AddWithValue("@id", conversa_id);

            var lista = new List<MensagemResumo>();
            await using var leitor = await comando.ExecuteReaderAsync();

            while (await leitor.ReadAsync())
            {
                var papel = leitor.GetString(0);
                var conteudo = leitor.GetString(1);
                var conteudoDescriptografado = cripto.DescriptografarChave(conteudo);
                lista.Add(new MensagemResumo(papel, conteudoDescriptografado, null));
            }

            return lista;
        }
        public async Task<List<MensagemResumo>> TodasMensagens(int id, string email)
        {
            await using var conn = await banco.OpenConnectionAsync();
            var sql = @"SELECT m.papel, m.conteudo, m.id
                        FROM mensagens m
                        JOIN conversas c ON c.id = m.conversa_id
                        JOIN usuarios u ON u.id = c.usuario_id
                        WHERE m.conversa_id = @id
                        AND u.email = @email
                        ORDER BY m.criado_em";
            await using var comando = new NpgsqlCommand(sql, conn);

            comando.Parameters.AddWithValue("@id", id);
            comando.Parameters.AddWithValue("@email", email);

            var lista = new List<MensagemResumo>();
            await using var leitor = await comando.ExecuteReaderAsync();

            while (await leitor.ReadAsync())
            {
                var papel = leitor.GetString(0);
                var conteudo = leitor.GetString(1);
                var idMensagem = leitor.GetInt64(2);
                var conteudoDescriptografado = cripto.DescriptografarChave(conteudo);
                lista.Add(new MensagemResumo(papel, conteudoDescriptografado, idMensagem));
            }

            return lista;
        }

        public async Task<bool> ConversaPertence(int id, string email)
        {
            await using var conn = await banco.OpenConnectionAsync();
            var sql = @"SELECT 1
                        FROM conversas c
                        JOIN usuarios u ON u.id = c.usuario_id
                        WHERE c.id = @id AND u.email = @email;";
            await using var comando = new NpgsqlCommand(sql, conn);

            comando.Parameters.AddWithValue("@id", id);
            comando.Parameters.AddWithValue("@email", email);

            var resultado = await comando.ExecuteScalarAsync();

            return resultado != null;
        }
        public async Task<bool> ApagarConversa(int idConversa, string email)
        {
            await using var conn = await banco.OpenConnectionAsync();
            var sql = @"WITH dona AS (
                SELECT c.id
                FROM conversas c
                JOIN usuarios u ON u.id = c.usuario_id
                WHERE c.id = @id AND u.email = @email
            ),
            apaga_mensagens AS (
                DELETE FROM mensagens
                WHERE conversa_id IN (SELECT id FROM dona)
            ),
            apaga_memoria AS (
                DELETE FROM memorias
                WHERE conversa_id IN (SELECT id FROM dona)
            )
            DELETE FROM conversas
            WHERE id IN (SELECT id FROM dona);";

            await using var comando = new NpgsqlCommand(sql, conn);

            comando.Parameters.AddWithValue("@id", idConversa);
            comando.Parameters.AddWithValue("@email", email);

            var resultado = await comando.ExecuteNonQueryAsync();
            return resultado > 0;
        }
        public async Task<bool> ApagarMensagem(long idMensagem, string email)
        {
            await using var conn = await banco.OpenConnectionAsync();
            var sql = @"WITH dona AS (
                SELECT c.id
                FROM mensagens m
                JOIN conversas c ON c.id = m.conversa_id
                JOIN usuarios u ON u.id = c.usuario_id
                WHERE m.id = @idMensagem AND u.email = @email
            ),
            apaga_memoria AS (
                DELETE FROM memorias
                WHERE conversa_id IN (SELECT id FROM dona)
            )
            DELETE FROM mensagens
            WHERE conversa_id IN (SELECT id FROM dona)
            AND id >= @idMensagem;";

            await using var comando = new NpgsqlCommand(sql, conn);

            comando.Parameters.AddWithValue("@idMensagem", idMensagem);
            comando.Parameters.AddWithValue("@email", email);

            var resultado = await comando.ExecuteNonQueryAsync();
            return resultado > 0;
        }
        public async Task<bool> RenomearConversa(int idConversa, string email, string novoNome)
        {
            await using var conn = await banco.OpenConnectionAsync();
            var sql = @"UPDATE conversas c
                SET titulo = @titulo
                FROM usuarios u
                WHERE c.id = @id
                AND u.id = c.usuario_id
                AND u.email = @email;";
            await using var comando = new NpgsqlCommand(sql, conn);

            comando.Parameters.AddWithValue("@id", idConversa);
            comando.Parameters.AddWithValue("@email", email);
            comando.Parameters.AddWithValue("@titulo", cripto.CriptografarChave(novoNome));

            var resultado = await comando.ExecuteNonQueryAsync();
            return resultado > 0;
        }

        public async Task<ModeloConversa> buscarModelo(int id)
        {
            await using var conn = await banco.OpenConnectionAsync();
            var sql = @"SELECT provedor, modelo FROM conversas WHERE id = @id;";
            await using var comando = new NpgsqlCommand(sql, conn);

            comando.Parameters.AddWithValue("@id", id);

            await using var leitor = await comando.ExecuteReaderAsync();

            if (await leitor.ReadAsync())
            {
                var provedor = leitor.GetString(0);
                var modelo = leitor.GetString(1);
                return new ModeloConversa(provedor, modelo);
            }
            if (leitor.IsDBNull(0) || leitor.IsDBNull(1))
                return null!;

            return null!;
        }

        public async Task<bool> ApagarConta(string email)
        {
            await using var conn = await banco.OpenConnectionAsync();

            var sql = "DELETE FROM usuarios WHERE email = @email";
            await using var comando = new NpgsqlCommand(sql, conn);
            comando.Parameters.AddWithValue("email", email);

            int linhas = await comando.ExecuteNonQueryAsync();
            return linhas > 0;
        }
    }
}