using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Hermes.Api.Services;
using MailKit;
using System.Text;
using System.Runtime.CompilerServices;


namespace Hermes.Api.Provedores
{

    public class OpenAiServices
    {
        public bool Pesquisou { get; private set; } = false;
        public bool jaPesquisou { get; private set; } = false;
        private static readonly HttpClient http = new();

        private readonly ChaveServices cripto;

        public OpenAiServices(ChaveServices cripto)
        {
            this.cripto = cripto;
        }

        public async IAsyncEnumerable<string> Enviar(string endpoint, string chave, string modelo, List<MensagemResumo> mensagens, string email, string? imagem = null, CancellationToken parar = default)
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

            var resposta = await http.SendAsync(requisicao, HttpCompletionOption.ResponseHeadersRead, parar);


            if (!resposta.IsSuccessStatusCode)
            {
                string json = await resposta.Content.ReadAsStringAsync();
                throw new Exception($"O provedor recusou ({(int)resposta.StatusCode}): {json}");

            }

            using var Stream = await resposta.Content.ReadAsStreamAsync(parar);
            using var leitor = new StreamReader(Stream);
            string? linha = await leitor.ReadLineAsync();

            string textoTodo = "";
            bool EhPesquisa = false;
            bool jaSoltou = false;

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

                            textoTodo += pedaco;

                            if (!jaSoltou && !EhPesquisa && textoTodo.Length >= 10)
                            {
                                if (textoTodo.TrimStart().StartsWith("[PESQUISA]"))
                                {
                                    EhPesquisa = true;
                                }
                                else
                                {
                                    yield return textoTodo;
                                    jaSoltou = true;
                                }
                            }
                            else if (jaSoltou && !string.IsNullOrEmpty(pedaco))
                            {
                                yield return pedaco;
                            }
                        }
                    }
                }

                linha = await leitor.ReadLineAsync(parar);
            }
            if (!EhPesquisa && !jaSoltou && textoTodo != "")
                yield return textoTodo;

            if (EhPesquisa && !jaPesquisou)
            {
                jaPesquisou = true;
                await foreach (var parte in ChamarPesquisa(textoTodo.Replace("[PESQUISA]", "").Trim(), email, endpoint, chave, modelo, mensagens, imagem, parar))
                    yield return parte;
                Pesquisou = true;
                EhPesquisa = false;
            }
            else if (EhPesquisa)
            {
                yield return "Pesquisei, mas não consegui montar a resposta. Tente perguntar de outro jeito.";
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
        public async Task<string> GerarImagemPolli(string chave, string modelo, string prompt)
        {
            string texto = Uri.EscapeDataString(prompt);
            string endereco = "https://gen.pollinations.ai/image/" + texto + "?model=" + Uri.EscapeDataString(modelo) + "&safe=nsfw&seed=" + Random.Shared.Next();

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
        public async Task<string> GerarImagemCloudFlare(string chave, string modelo, string prompt, string apiToken)
        {
            HttpClient client = new HttpClient();
            string endereco = $"https://api.cloudflare.com/client/v4/accounts/{chave}/ai/run/@cf/black-forest-labs/flux-1-schnell";

            client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", apiToken);

            var body = new
            {
                prompt = prompt,
                steps = 4
            };

            var json = JsonSerializer.Serialize(body);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var request = new HttpRequestMessage(HttpMethod.Post, endereco)
            {
                Content = content
            };

            var resposta = await client.SendAsync(request);

            if (!resposta.IsSuccessStatusCode)
            {
                string erro = await resposta.Content.ReadAsStringAsync();
                throw new Exception($"O provedor recusou ({(int)resposta.StatusCode}): {erro}");
            }

            string jsonResposta = await resposta.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(jsonResposta);
            return "data:image/jpeg;base64," + doc.RootElement.GetProperty("result").GetProperty("image").GetString()!;
        }

        public async Task<string> Pesquisar(string busca, string apiKey, string Endpoint)
        {
            var body = new
            {
                query = busca,
                search_depth = "basic",
                max_results = 5
            };

            var json = JsonSerializer.Serialize(body);

            var content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json"
            );

            var requisicao = new HttpRequestMessage(HttpMethod.Post, Endpoint);
            requisicao.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
            requisicao.Content = content;

            var response = await http.SendAsync(requisicao);


            response.EnsureSuccessStatusCode();

            string jsonResposta = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(jsonResposta);

            string texto = "";
            foreach (var item in doc.RootElement.GetProperty("results").EnumerateArray())
            {
                string titulo = item.GetProperty("title").GetString() ?? "";
                string url = item.GetProperty("url").GetString() ?? "";
                string trecho = item.GetProperty("content").GetString() ?? "";

                if (trecho.Length > 800)
                    trecho = trecho.Substring(0, 800) + "...";

                texto += $"{titulo}\n{url}\n{trecho}\n\n";
            }

            if (texto == "")
                return "A pesquisa não encontrou nenhum resultado.";

            return texto;
        }
        public async IAsyncEnumerable<string> ChamarPesquisa(string busca, string email, string endpoint, string chave, string modelo, List<MensagemResumo> mensagens, string? imagem = null, CancellationToken parar = default)
        {
            var chaveUsuario = await cripto.ObterChave(email);
            var chaves = chaveUsuario.FirstOrDefault(c => c.Provedor == "Tavily");
            if (chaves == null) yield break;

            var provedor = ListaProvedores.VerificarNome(chaves.Provedor);
            if (provedor == null) yield break;

            var resposta = await Pesquisar(busca, chaves.Chave, provedor.Endpoint);
            if (resposta != "")
            {
                // entra antes da mensagem do usuário, porque o Enviar coloca a foto na última da lista
                mensagens.Insert(mensagens.Count - 1, new MensagemResumo("system", "A pesquisa já foi feita. Responda agora usando este resultado e não escreva [PESQUISA].\n\nResultado da pesquisa na internet:\n" + resposta, null));

                await foreach (var parte in Enviar(endpoint, chave, modelo, mensagens, email, imagem, parar))
                    yield return parte;
            }
        }
    }
}
