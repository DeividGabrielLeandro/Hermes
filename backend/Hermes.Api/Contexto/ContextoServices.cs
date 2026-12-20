using Hermes.Api.Services;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Hermes.Api.Provedores;

namespace Hermes.Api.Contexto
{
    public class ContextoServices
    {
        private int LimiteMensagensLidas { get; set; } = 100;
        private readonly RegrasResumo regras;
        private readonly ConfigMemoria config;
        private readonly ChaveServices cripto;
        private readonly MemoriaServices memoria;
        private readonly ConversaServices conversa;

        public ContextoServices(ChaveServices cripto, MemoriaServices memoria, ConversaServices conversa, ConfigMemoria config, RegrasResumo regras)
        {
            this.cripto = cripto;
            this.memoria = memoria;
            this.conversa = conversa;
            this.config = config;
            this.regras = regras;
        }

        public async Task<bool> GerarResumo(string escopo, int? conversaId, string email, string? provedor)
        {
            string apiKey = "";
            string prompt = "";
            bool atualizarResumo = false;
            switch (escopo)
            {
                case "conversa":
                    prompt = regras.promptContexto_Conversa();
                    break;
                case "pasta":
                    prompt = regras.promptContexto_Pasta(provedor!);
                    break;
                case "geral":
                    prompt = regras.promptContexto_Geral();
                    break;
            }

            var chaveApi = await cripto.ObterChave(email);


            var antigo = await memoria.ContextoAntigo(escopo, conversaId, email, provedor);
            string resumoAntigo = antigo?.Texto ?? "";
            long ultimaId = antigo?.UltimaMensagemId ?? 0;

            DateTime corte1 = DateTime.UtcNow.Date + config.Horario1.ToTimeSpan();
            DateTime corte2 = DateTime.UtcNow.Date + config.Horario2.ToTimeSpan();
            DateTime corte3 = DateTime.UtcNow.Date + config.Horario3.ToTimeSpan();

            if (antigo == null)
            {
                atualizarResumo = true;
            }
            else
            {
                if (memoria.UltimoCorte(corte1, antigo.AtualizadoEm) || memoria.UltimoCorte(corte2, antigo.AtualizadoEm) ||
                memoria.UltimoCorte(corte3, antigo.AtualizadoEm) || memoria.UltimoCorte(corte3.AddDays(-1), antigo.AtualizadoEm))
                    atualizarResumo = true;
            }

            if (escopo != "conversa" && !atualizarResumo)
                return false;

            var mensagens = await memoria.BuscarMensagens(escopo, conversaId, email, provedor, ultimaId, LimiteMensagensLidas);
            if (mensagens.Count == 0)
                return false;

            if (escopo == "conversa" && mensagens.Count <= config.MensagensRecentes) return false;

            string transcricao = "RESUMO ANTERIOR:\n" + resumoAntigo + "\n\nMENSAGENS NOVAS:\n";

            foreach (var item in mensagens)
            {
                string texto = item.Conteudo;

                if (texto.Length > 500)
                {
                    texto = texto.Substring(0, 500) + "...";
                }

                string quem = item.Papel == "user" ? "Usuário" : "IA";
                transcricao += quem + ": " + texto + "\n"; 
            }

            List<MensagemResumo> resumo = new List<MensagemResumo>();
            resumo.Add(new MensagemResumo("system", prompt, null));
            resumo.Add(new MensagemResumo("user", transcricao, null));

            foreach (var nome in regras.PrioridadeResumo)
            {
                var chaveCerta = chaveApi.FirstOrDefault(c => c.Provedor == nome);
                if (chaveCerta != null)
                {
                    apiKey = chaveCerta.Chave;
                }


                if (chaveCerta == null) continue;

                var modelo = ListaProvedores.EncontrarContexto(apiKey);
                if (modelo == null) continue;

                try
                {
                    var Contexto = await Enviar(modelo.Endpoint, apiKey, modelo.Modelo, resumo, transcricao);

                    long ultimaMensagemResumida = mensagens[^1].Id;
                    await memoria.SalvarMemoria(escopo, conversaId, email, provedor, Contexto, ultimaMensagemResumida);
                    return true;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[falha no resumo {escopo}: {ex.Message}]");
                }
            }
            return false;

        }

        public async Task<bool> GerarTitulo(string endpoint, string chave, string modelo, string mensagem, string respostaMensagem, string email, int idConversa)
        {
            var Titulo = await CriarTitulo(endpoint, chave, modelo, mensagem, respostaMensagem);
            return await conversa.SalvarTitulo(Titulo, email, idConversa);
        }

        private static readonly HttpClient http = new();

        public async Task<string> Enviar(string endpoint, string chave, string modelo, List<MensagemResumo> mensagens, string contextoAntigo)
        {
            var requisicao = new HttpRequestMessage(HttpMethod.Post, endpoint.TrimEnd('/') + "/chat/completions");
            requisicao.Headers.Authorization = new AuthenticationHeaderValue("Bearer", chave);
            requisicao.Content = JsonContent.Create(new
            {
                model = modelo,
                max_tokens = 2048,
                messages = mensagens.Select(m => new { role = m.Papel == "model" ? "assistant" : m.Papel, content = m.Conteudo })
            });

            var resposta = await http.SendAsync(requisicao);
            string json = await resposta.Content.ReadAsStringAsync();

            if (!resposta.IsSuccessStatusCode)
                throw new Exception($"O provedor recusou ({(int)resposta.StatusCode}): {json}");

            using var doc = JsonDocument.Parse(json);
            return doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString()!;
        }
        public async Task<string> CriarTitulo(string endpoint, string chave, string modelo, string mensagem, string respostaMensagem)
        {
            var requisicao = new HttpRequestMessage(HttpMethod.Post, endpoint.TrimEnd('/') + "/chat/completions");
            requisicao.Headers.Authorization = new AuthenticationHeaderValue("Bearer", chave);
            requisicao.Content = JsonContent.Create(new
            {
                model = modelo,
                max_tokens = 2048,
                messages = new[]
                {
                    new { role = "system", content = "Crie um título curto, de até 5 palavras, em português, para a conversa abaixo. Responda só com o título, sem aspas e sem ponto final." },
                    new { role = "user", content = $"Mensagem do usuário: {mensagem}\n\nResposta: {respostaMensagem}" }
                }
            });

            var resposta = await http.SendAsync(requisicao);
            string json = await resposta.Content.ReadAsStringAsync();

            if (!resposta.IsSuccessStatusCode)
                throw new Exception($"O provedor recusou ({(int)resposta.StatusCode}): {json}");

            using var doc = JsonDocument.Parse(json);
            return doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString()!;
        }
    }
}