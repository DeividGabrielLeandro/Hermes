using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Npgsql;
using System.Text;
using Hermes.Api.Services;

namespace Hermes.Api.Contexto
{
    public class ConfigMemoria
    {
        private readonly NpgsqlDataSource banco;
        public ConfigMemoria(NpgsqlDataSource banco)
        {
            this.banco = banco;
        }
        public record ConfiguracaoMemoria(bool ContextoGeral, bool ContextoPasta, bool ContextoConversa, int LimitePalavrasConversa, int LimitePalavrasPasta,
        int LimitePalavrasGeral, int MensagensRecentes);

        public bool ContextoGeral { get; set; } = false;
        public bool ContextoPasta { get; set; } = true;
        public bool ContextoConversa { get; set; } = true;
        public TimeOnly Horario1 { get; set; } = new TimeOnly(3, 0);
        public TimeOnly Horario2 { get; set; } = new TimeOnly(15, 0);
        public TimeOnly Horario3 { get; set; } = new TimeOnly(21, 0);

        public int LimitePalavrasConversa { get; set; } = 400;
        public int LimitePalavrasPasta { get; set; } = 500;
        public int LimitePalavrasGeral { get; set; } = 300;
        public int MensagensRecentes { get; set; } = 15;

        public void AlimentarConfig(ConfiguracaoMemoria configuracao)
        {
            ContextoGeral = configuracao.ContextoGeral;
            ContextoPasta = configuracao.ContextoPasta;
            ContextoConversa = configuracao.ContextoConversa;
            LimitePalavrasConversa = configuracao.LimitePalavrasConversa;
            LimitePalavrasPasta = configuracao.LimitePalavrasPasta;
            LimitePalavrasGeral = configuracao.LimitePalavrasGeral;
            MensagensRecentes = configuracao.MensagensRecentes;
        }
        public async Task<ConfiguracaoMemoria> BuscarConfig(string email)
        {
            await using var conn = await banco.OpenConnectionAsync();

            var sql = @"SELECT contexto_geral, contexto_pasta, contexto_conversa,
                   limite_palavras_geral, limite_palavras_pasta, limite_palavras_conversa,
                   mensagens_recentes
            FROM config_memoria
            WHERE usuario_id = (SELECT id FROM usuarios WHERE email = @email)";


            await using var comando = new NpgsqlCommand(sql, conn);

            comando.Parameters.AddWithValue("@email", email);

            await using var leitor = await comando.ExecuteReaderAsync();

            while (await leitor.ReadAsync())
            {
                bool contextoGeral = leitor.GetBoolean(0);
                bool contextoPasta = leitor.GetBoolean(1);
                bool contextoConversa = leitor.GetBoolean(2);
                int limitePalavrasGeral = leitor.GetInt32(3);
                int limitePalavrasPasta = leitor.GetInt32(4);
                int limitePalavrasConversa = leitor.GetInt32(5);
                int mensagensRecentes = leitor.GetInt32(6);

                var config = new ConfiguracaoMemoria(contextoGeral, contextoPasta, contextoConversa, limitePalavrasConversa,
                limitePalavrasPasta, limitePalavrasGeral, mensagensRecentes);
                return config;
            }
            return null!;
        }
        public async Task<bool> SalvarConfig(string email, Config dados)
        {
            await using var conn = await banco.OpenConnectionAsync();

            var sql = @"INSERT INTO config_memoria (usuario_id, contexto_geral, contexto_pasta, contexto_conversa,
                   limite_palavras_geral, limite_palavras_pasta, limite_palavras_conversa, mensagens_recentes)
            VALUES ((SELECT id FROM usuarios WHERE email = @email), @geral, @pasta, @conversa,
                   @palavrasGeral, @palavrasPasta, @palavrasConversa, @mensagens)
            ON CONFLICT (usuario_id) DO UPDATE SET
                   contexto_geral = EXCLUDED.contexto_geral,
                   contexto_pasta = EXCLUDED.contexto_pasta,
                   contexto_conversa = EXCLUDED.contexto_conversa,
                   limite_palavras_geral = EXCLUDED.limite_palavras_geral,
                   limite_palavras_pasta = EXCLUDED.limite_palavras_pasta,
                   limite_palavras_conversa = EXCLUDED.limite_palavras_conversa,
                   mensagens_recentes = EXCLUDED.mensagens_recentes";


            await using var comando = new NpgsqlCommand(sql, conn);

            comando.Parameters.AddWithValue("email", email);
            comando.Parameters.AddWithValue("geral", dados.ContextoGeral);
            comando.Parameters.AddWithValue("pasta", dados.ContextoPasta);
            comando.Parameters.AddWithValue("conversa", dados.ContextoConversa);
            comando.Parameters.AddWithValue("palavrasGeral", dados.LimitePalavrasGeral);
            comando.Parameters.AddWithValue("palavrasPasta", dados.LimitePalavrasPasta);
            comando.Parameters.AddWithValue("palavrasConversa", dados.LimitePalavrasConversa);
            comando.Parameters.AddWithValue("mensagens", dados.MensagensRecentes);

            int linhas = await comando.ExecuteNonQueryAsync();
            return linhas > 0;
        }
    }
}