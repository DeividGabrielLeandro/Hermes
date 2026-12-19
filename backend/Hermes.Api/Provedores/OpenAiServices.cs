using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Hermes.Api.Services;
using MailKit;

namespace Hermes.Api.Provedores
{

    public class OpenAiServices
    {
        private static readonly HttpClient http = new();

        public async IAsyncEnumerable<string> Enviar(string endpoint, string chave, string modelo, List<MensagemResumo> mensagens)
        {
            var requisicao = new HttpRequestMessage(HttpMethod.Post, endpoint.TrimEnd('/') + "/chat/completions");
            requisicao.Headers.Authorization = new AuthenticationHeaderValue("Bearer", chave);
            requisicao.Content = JsonContent.Create(new
            {
                model = modelo,
                max_tokens = 4000,
                messages = mensagens.Select(m => new { role = m.Papel == "model" ? "assistant" : m.Papel, content = m.Conteudo }),
                stream = true
            });

            var resposta = await http.SendAsync(requisicao, HttpCompletionOption.ResponseHeadersRead);


            if (!resposta.IsSuccessStatusCode)
            {
                string json = await resposta.Content.ReadAsStringAsync();
                throw new Exception($"O provedor recusou ({(int)resposta.StatusCode}): {json}");

            }

            using var Stream = await resposta.Content.ReadAsStreamAsync();
            using var leitor = new StreamReader(Stream);
            string? linha = await leitor.ReadLineAsync();

            while (linha != null)
            {
                if (linha.StartsWith("data:"))
                {
                    var dados = linha.Substring(5).Trim();

                    if (dados.StartsWith("[DONE]"))
                    {
                        break;
                    }

                    using var documento = JsonDocument.Parse(dados);
                    var choices = documento.RootElement.GetProperty("choices");

                    if (choices.GetArrayLength() > 0)
                    {
                        if (choices[0].TryGetProperty("delta", out var delta) &&
                            delta.TryGetProperty("content", out var content))
                        {
                            var pedaco = content.GetString();

                            if (!string.IsNullOrEmpty(pedaco))
                                yield return pedaco;
                        }
                    }
                }

                linha = await leitor.ReadLineAsync();
            }
        }
        public async Task<List<string>?> ListarModelos(string endpoint, string chave)
        {
            var requisicao = new HttpRequestMessage(HttpMethod.Get, endpoint.TrimEnd('/') + "/models");
            requisicao.Headers.Authorization = new AuthenticationHeaderValue("Bearer", chave);

            var resposta = await http.SendAsync(requisicao);
            string json = await resposta.Content.ReadAsStringAsync();

            if (!resposta.IsSuccessStatusCode)
                return null!;

            using var doc = JsonDocument.Parse(json);
            var modelos = new List<string>();

            foreach (var item in doc.RootElement.GetProperty("data").EnumerateArray())
            {
                modelos.Add(item.GetProperty("id").GetString()!);
            }

            return modelos;
        }
    }
}
