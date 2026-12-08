using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Cryptography;
using Npgsql;
using System.Text;
using Hermes.Api.Services;
using System.Net.Http.Headers;

namespace Hermes.Api.Contexto
{
    public class MemoriaServices
    {
        public record MensagensConversa(long Id, string Papel, string Conteudo);
        public record Memoria(string Texto, long UltimaMensagemId, DateTime AtualizadoEm);
        private readonly NpgsqlDataSource banco;
        private readonly ChaveServices cripto;

        public MemoriaServices(NpgsqlDataSource banco, ChaveServices cripto)
        {
            this.banco = banco;
            this.cripto = cripto;
        }
        public async Task<Memoria?> ContextoAntigo(string escopo, int? conversaId, string email, string? provedor)
        {
            await using var conn = await banco.OpenConnectionAsync();

            var sql = @"SELECT texto, ultima_mensagem_id, atualizado_em
                        FROM memorias
                        WHERE usuario_id = (SELECT id FROM usuarios WHERE email = @email)
                        AND escopo = @escopo";

            switch (escopo)
            {
                case "conversa":
                    sql += " AND conversa_id = @conversaId";
                    break;
                case "pasta":
                    sql += " AND provedor = @provedor";
                    break;
                case "geral":
                    break;
            }

            await using var comando = new NpgsqlCommand(sql, conn);

            comando.Parameters.AddWithValue("@email", email);
            comando.Parameters.AddWithValue("@escopo", escopo);
            if (escopo == "conversa") comando.Parameters.AddWithValue("@conversaId", conversaId!);
            if (escopo == "pasta") comando.Parameters.AddWithValue("@provedor", provedor!);

            await using var leitor = await comando.ExecuteReaderAsync();

            if (await leitor.ReadAsync())
            {
                var texto = leitor.GetString(0);
                var textoDescriptografado = cripto.DescriptografarChave(texto);
                var ultima_mensagem_id = leitor.GetInt64(1);
                var atualizado_em = leitor.GetDateTime(2);
                return new Memoria(textoDescriptografado, ultima_mensagem_id, atualizado_em);
            }

            return null!;
        }
        public async Task<bool> SalvarMemoria(string escopo, long? conversaId, string email, string? provedor, string texto, long ultimaMensagemId)
        {
            await using var conn = await banco.OpenConnectionAsync();

            var sql = @"INSERT INTO memorias (usuario_id, escopo, provedor, conversa_id, texto, ultima_mensagem_id)
        VALUES ((SELECT id FROM usuarios WHERE email = @email), @escopo, @provedor, @conversaId, @texto, @ultimaMensagemId)";

            switch (escopo)
            {
                case "conversa":
                    sql += " ON CONFLICT (conversa_id) WHERE escopo = 'conversa'";
                    break;
                case "pasta":
                    sql += " ON CONFLICT (usuario_id, provedor) WHERE escopo = 'pasta'";
                    break;
                case "geral":
                    sql += " ON CONFLICT (usuario_id) WHERE escopo = 'geral'";
                    break;
            }

            sql += @" DO UPDATE SET texto = EXCLUDED.texto,
               ultima_mensagem_id = EXCLUDED.ultima_mensagem_id,
               atualizado_em = now()";

            await using var comando = new NpgsqlCommand(sql, conn);

            comando.Parameters.AddWithValue("@email", email);
            comando.Parameters.AddWithValue("@escopo", escopo);
            comando.Parameters.AddWithValue("@texto", cripto.CriptografarChave(texto));
            comando.Parameters.AddWithValue("@ultimaMensagemId", ultimaMensagemId);
            comando.Parameters.AddWithValue("@provedor", (object?)provedor ?? DBNull.Value);
            comando.Parameters.AddWithValue("@conversaId", (object?)conversaId ?? DBNull.Value);

            int linhas = await comando.ExecuteNonQueryAsync();
            return linhas > 0;
        }
        public async Task<List<MensagensConversa>> BuscarMensagens(string escopo, int? conversaId, string email, string? provedor, long ultima_mensagem_id, int limite)
        {
            await using var conn = await banco.OpenConnectionAsync();

            var sql = @"SELECT m.id, m.papel, m.conteudo
                        FROM mensagens m
                        JOIN conversas c ON c.id = m.conversa_id
                        WHERE c.usuario_id = (SELECT id FROM usuarios WHERE email = @email)
                        AND m.id > @ultimaId";

            switch (escopo)
            {
                case "conversa":
                    sql += " AND c.id = @conversaId";
                    break;
                case "pasta":
                    sql += " AND c.provedor = @provedor";
                    break;
                case "geral":
                    break;
            }

            sql += @" ORDER BY m.id LIMIT @limite";

            await using var comando = new NpgsqlCommand(sql, conn);

            comando.Parameters.AddWithValue("@email", email);
            comando.Parameters.AddWithValue("@ultimaId", ultima_mensagem_id);
            comando.Parameters.AddWithValue("@limite", limite);
            comando.Parameters.AddWithValue("@provedor", (object?)provedor ?? DBNull.Value);
            comando.Parameters.AddWithValue("@conversaId", (object?)conversaId ?? DBNull.Value);
            await using var leitor = await comando.ExecuteReaderAsync();

            List<MensagensConversa> mensagens = new List<MensagensConversa>();
            while (await leitor.ReadAsync())
            {
                var conversa_id = leitor.GetInt64(0);
                var papel = leitor.GetString(1);
                var conteudo = leitor.GetString(2);
                var textoDescriptografado = cripto.DescriptografarChave(conteudo);

                mensagens.Add(new MensagensConversa(conversa_id, papel, textoDescriptografado));
            }
            return mensagens;
        }
        public bool UltimoCorte(DateTime horarioCorte, DateTime horarioResumo)
        {
            DateTime horarioAtual = DateTime.UtcNow;

            if (horarioCorte > horarioResumo && horarioCorte <= horarioAtual)
            {
                return true;
            }
            return false;
        }
    }
}