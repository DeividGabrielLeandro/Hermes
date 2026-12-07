using Hermes.Api.Services;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Hermes.Api.Provedores;

namespace Hermes.Api.Contexto
{
    public class ContextoServices
    {
        private int LimiteMensagensLidas { get; set; } = 200;
        private readonly ConfigMemoria config = new();
        private readonly RegrasResumo regras = new();
        private readonly ChaveServices cripto;
        private readonly MemoriaServices memoria;

        public ContextoServices(ChaveServices cripto, MemoriaServices memoria)
        {
            this.cripto = cripto;
            this.memoria = memoria;
        }

        public async Task<bool> GerarResumo(string escopo, int? conversaId, string email, string? provedor)
        {
            string apiKey = "";
            string prompt = "";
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
            foreach (var nome in regras.PrioridadeResumo)
            {
                var chaveCerta = chaveApi.FirstOrDefault(c => c.Provedor == nome);
                if (chaveCerta != null)
                {
                    apiKey = chaveCerta.Chave;
                    break;
                }
            }

            if (apiKey == "")
                return false;

            var modelo = ListaProvedores.EncontrarContexto(apiKey);
            if (modelo == null) return false;

            var antigo = await memoria.ContextoAntigo(escopo, conversaId, email, provedor);
            string resumoAntigo = antigo?.Texto ?? "";
            long ultimaId = antigo?.UltimaMensagemId ?? 0;

            var mensagens = await memoria.BuscarMensagens(escopo, conversaId, email, provedor, ultimaId, LimiteMensagensLidas);
            if (mensagens.Count == 0)
                return false;
            
            if (escopo == "conversa" && mensagens.Count <= config.mensagensRecentes) return false;

            string transcricao = "RESUMO ANTERIOR:\n" + resumoAntigo + "\n\nMENSAGENS NOVAS:\n";

            foreach (var mensagem in mensagens)
            {
                transcricao += mensagem.Papel + ": " + mensagem.Conteudo + "\n";
            }
            List<MensagemResumo> resumo = new List<MensagemResumo>();
            resumo.Add(new MensagemResumo("system", prompt));
            resumo.Add(new MensagemResumo("user", transcricao));

            try
            {
                var Contexto = await Enviar(modelo.Endpoint, apiKey, modelo.Modelo, resumo, transcricao);

                long ultimaMensagemResumida = mensagens[^1].Id;
                await memoria.SalvarMemoria(escopo, conversaId, email, provedor, Contexto, ultimaMensagemResumida);
                return true;
            }
            catch
            {
                return false;
            }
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
    }
}