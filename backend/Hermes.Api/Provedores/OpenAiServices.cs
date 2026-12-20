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

        public async IAsyncEnumerable<string> Enviar(string endpoint, string chave, string modelo, List<MensagemResumo> mensagens, string? imagem = null)
        {
            // cada mensagem vira { role, content }; a lista é de object porque a mensagem com imagem tem outro formato
            List<object> mensagensApi = mensagens
                .Select(m => (object)new { role = m.Papel == "model" ? "assistant" : m.Papel, content = m.Conteudo })
                .ToList();

            // se veio imagem, a última mensagem (a do usuário) vai com o texto e a imagem juntos,
            // no formato da OpenAI: o content vira uma lista com uma parte de texto e uma de imagem
            if (imagem != null)
            {
                var ultima = mensagens[^1];
                mensagensApi[^1] = new
                {
                    role = "user",
                    content = new object[]
                    {
                        new { type = "text", text = ultima.Conteudo },
                        new { type = "image_url", image_url = new { url = imagem } }
                    }
                };
            }

            var requisicao = new HttpRequestMessage(HttpMethod.Post, endpoint.TrimEnd('/') + "/chat/completions");
            requisicao.Headers.Authorization = new AuthenticationHeaderValue("Bearer", chave);
            requisicao.Content = JsonContent.Create(new
            {
                model = modelo,
                max_tokens = 4000,
                messages = mensagensApi,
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
        public async Task<string> Transcrever(string chave, IFormFile audio)
        {
            var pacote = new MultipartFormDataContent();
            pacote.Add(new StreamContent(audio.OpenReadStream()), "file", "audio.webm");
            pacote.Add(new StringContent("whisper-large-v3-turbo"), "model");
            pacote.Add(new StringContent("pt"), "language"); 

            var requisicao = new HttpRequestMessage(HttpMethod.Post, "https://api.groq.com/openai/v1/audio/transcriptions");
            requisicao.Headers.Authorization = new AuthenticationHeaderValue("Bearer", chave);
            requisicao.Content = pacote;

            var resposta = await http.SendAsync(requisicao);
            string json = await resposta.Content.ReadAsStringAsync();

            if (!resposta.IsSuccessStatusCode)
                throw new Exception($"O provedor recusou ({(int)resposta.StatusCode}): {json}");

            using var doc = JsonDocument.Parse(json);
            return doc.RootElement.GetProperty("text").GetString()!;
        }
        public async Task<string> GerarImagem(string chave, string modelo, string prompt)
        {
            string texto = Uri.EscapeDataString(prompt);
            string endereco = "https://gen.pollinations.ai/image/" + texto + "?model=" + Uri.EscapeDataString(modelo);

            var requisicao = new HttpRequestMessage(HttpMethod.Get, endereco);
            requisicao.Headers.Authorization = new AuthenticationHeaderValue("Bearer", chave);

            var resposta = await http.SendAsync(requisicao);

            if (!resposta.IsSuccessStatusCode)
            {
                string erro = await resposta.Content.ReadAsStringAsync();
                throw new Exception($"O provedor recusou ({(int)resposta.StatusCode}): {erro}");
            }

            byte[] bytes = await resposta.Content.ReadAsByteArrayAsync();

            string tipo = resposta.Content.Headers.ContentType?.MediaType ?? "image/jpeg";

            if (!tipo.StartsWith("image/"))
                throw new Exception($"O Pollinations não devolveu uma imagem: {System.Text.Encoding.UTF8.GetString(bytes)}");

            string b64 = Convert.ToBase64String(bytes);
            return "data:" + tipo + ";base64," + b64;
        }
    }
}
