using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Hermes.Api.Provedores;
using Hermes.Api.Services;
using System.Text;
using System.Text.Json;
using System.Net.Http.Headers;
using Hermes.Api.Contexto;

namespace Hermes.Api.ModoCaduceu
{
    public class CaduceuServices
    {

        public bool Pesquisou { get; private set; } = false;
        public bool jaPesquisou { get; private set; } = false;
        public bool jaTrocouCodigo { get; private set; } = false;
        public bool jaTrocouTexto { get; private set; } = false;
        public bool jaPensou { get; private set; } = false;
        private bool jaTrocou => jaTrocouCodigo || jaTrocouTexto || jaPensou;
        public bool jaDeuErro { get; private set; } = false;
        public List<string> Respostas { get; private set; }
        private static readonly HttpClient http = new();

        private readonly ChaveServices cripto;
        private readonly RegrasResumo resumo;

        public CaduceuServices(ChaveServices cripto, RegrasResumo resumo)
        {
            this.cripto = cripto;
            this.resumo = resumo;
        }
        public async Task<string> Enviar(string endpoint, string chave, string modelo, List<MensagemResumo> mensagens, string email, string? imagem = null, CancellationToken parar = default, int? tempo = null)
        {

            var chaveUsuario = await cripto.ObterChave(email);
            bool temCodigo = ListaProvedores.ModelosCodigo.Any(m => chaveUsuario.Any(c => c.Provedor == m.Nome));
            bool temTexto = ListaProvedores.ModelosTexto.Any(m => chaveUsuario.Any(c => c.Provedor == m.Nome));

            string etiquetaPedida = "";
            if (!jaTrocou)
            {
                string pedido = mensagens[^1].Conteudo.Trim();
                string comeco = pedido.ToUpper().Replace("Ó", "O");

                foreach (var etiqueta in new[] { "[PENSAR]", "[CODIGO]", "[TEXTO]" })
                {
                    if (comeco.StartsWith(etiqueta))
                    {
                        etiquetaPedida = etiqueta;
                        pedido = pedido.Substring(etiqueta.Length).Trim();
                        if (pedido == "")
                            pedido = "Responda ao meu pedido anterior.";
                        mensagens[^1] = new MensagemResumo("user", pedido, null);
                    }
                }
            }

            var copia = new List<MensagemResumo>(mensagens);

            if (temCodigo && !jaTrocou)
            {
                copia.Insert(copia.Count - 1, new MensagemResumo("system", @"Modo código:
                Passa a mensagem para um modelo especialista em programação, que responde sozinho e de uma vez.
                É bom para criar, corrigir, mudar ou explicar código, sites, jogos e scripts, e costuma ser rápido.
                Para chamar, responda somente [CODIGO], sem mais nada.", null));
            }
            if (temTexto && !jaTrocou)
            {
                copia.Insert(copia.Count - 1, new MensagemResumo("system", @"Modo texto:
                Passa a mensagem para um modelo que escreve melhor do que você, que responde sozinho e de uma vez.
                É bom para textos em que a escrita importa, como redação, carta, história, artigo ou revisão.
                Para chamar, responda somente [TEXTO], sem mais nada.", null));
            }
            if (!jaTrocou)
            {
                copia.Insert(copia.Count - 1, new MensagemResumo("system", @"Modo pensar:
                Três modelos de texto analisam a mensagem separados: um resolve, um procura erros e um tenta outro caminho.
                Depois, um quarto modelo junta tudo em uma resposta só. Serve para qualquer assunto, inclusive código.
                É bom quando vale a pena ver o pedido por mais de um lado, e o usuário espera alguns minutos pela resposta.
                Para chamar, responda somente [PENSAR], sem mais nada.

                Quem é você aqui:
                Você é o primeiro modelo a ler a mensagem. É pequeno e rápido: vai bem em conversa, dúvidas e respostas curtas,
                mas erra mais em código grande, texto longo e pedido com muitas regras. Os modos chamam modelos mais fortes.
                Passar a mensagem para eles é normal, faz parte do seu trabalho e costuma dar um resultado melhor.

                Como escolher:
                Antes de escrever, pense no tamanho da resposta e na chance de você errar. Depois escolha: responder direto ou
                chamar o modo que vai dar a melhor resposta. A escolha é sua.
                Se o usuário pedir um modo pelo nome, como: usa o modo pensar, ele já escolheu: chame esse modo.
                As regras de formato que o usuário escreveu, como entregar o código completo, são para quem vai responder.
                Se você chamar um modo, a sua resposta é só a etiqueta dele, sem código e sem explicar a escolha.
                Respostas antigas podem começar com 🧠 Função pensar, 💻 Modelo código ou 📝 Modelo texto. É o site que coloca,
                para mostrar quem respondeu. Não copie, e escolha pelo pedido de agora.", null));
            }

            List<object> mensagensApi = copia
                .Select(m => (object)new { role = m.Papel == "model" ? "assistant" : m.Papel, content = m.Conteudo })
                .ToList();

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

            string respostaApi = etiquetaPedida;

            if (etiquetaPedida == "")
            {
                var requisicao = new HttpRequestMessage(HttpMethod.Post, endpoint.TrimEnd('/') + "/chat/completions");
                requisicao.Headers.Authorization = new AuthenticationHeaderValue("Bearer", chave);
                requisicao.Content = JsonContent.Create(new
                {
                    model = modelo,
                    max_tokens = 4000,
                    messages = mensagensApi,
                });

                using var despertador = CancellationTokenSource.CreateLinkedTokenSource(parar);
                if (tempo != null)
                    despertador.CancelAfter(TimeSpan.FromSeconds(tempo.Value));

                var resposta = await http.SendAsync(requisicao, despertador.Token);
                string json = await resposta.Content.ReadAsStringAsync();

                if (!resposta.IsSuccessStatusCode)
                    throw new Exception($"O provedor recusou ({(int)resposta.StatusCode}): {json}");

                if (resposta.Headers.Contains("X-Pollinations-Notice"))
                    throw new Exception("O Pollinations está sem saldo.");              

                using var doc = JsonDocument.Parse(json);
                respostaApi = doc.RootElement
                    .GetProperty("choices")[0]
                    .GetProperty("message")
                    .GetProperty("content")
                    .GetString()!;
            }

            bool EhPesquisa = false;
            bool trocarCodigo = false;
            bool trocarTexto = false;
            bool trocarPensar = false;

            if (!EhPesquisa || !trocarCodigo)
            {
                if (respostaApi.TrimStart().StartsWith("[PESQUISA]"))
                {
                    EhPesquisa = true;
                }
                if (respostaApi.TrimStart().StartsWith("[CODIGO]"))
                {
                    trocarCodigo = true;
                }
                if (respostaApi.TrimStart().StartsWith("[TEXTO]"))
                {
                    trocarTexto = true;
                }
                if (respostaApi.TrimStart().StartsWith("[PENSAR]"))
                {
                    trocarPensar = true;
                }
            }

            if (!trocarPensar && !trocarTexto && !trocarCodigo && !EhPesquisa && respostaApi != "")
                return respostaApi;

            if (EhPesquisa && !jaPesquisou)
            {
                jaPesquisou = true;
                EhPesquisa = false;
                var pesquisa = await ChamarPesquisa(respostaApi.Replace("[PESQUISA]", "").Trim(), email, endpoint, chave, modelo, mensagens, imagem, parar);
                Pesquisou = true;
                return pesquisa;
            }
            else if (EhPesquisa)
            {
                return "Pesquisei, mas não consegui montar a resposta. Tente perguntar de outro jeito.";
            }

            if (trocarCodigo && !jaTrocou)
            {
                jaTrocouCodigo = true;
                trocarCodigo = false;

                mensagens.Insert(mensagens.Count - 1, new MensagemResumo("system", @"Você é o modelo de código do Hermes e foi chamado para assumir esta resposta. 
                    Responda direto à última mensagem do usuário, com o código completo e funcionando, em blocos de código com o nome da linguagem. 
                    Depois, explique em poucas linhas como funciona e como rodar.
                    Se você não conhecer o que foi pedido, como um jogo, uma biblioteca ou um site, ou não tiver certeza de como
                    funciona, use a pesquisa antes de escrever o código, se ela estiver disponível e ainda não tiver sido feita.
                    Se não estiver, diga em uma frase o que você entendeu do pedido e siga.
                    Não escreva [CODIGO] e não comente que houve troca de modelo.", null));

                foreach (var item in ListaProvedores.ModelosCodigo)
                {
                    var chaveLeitor = chaveUsuario.FirstOrDefault(c => c.Provedor == item.Nome);
                    if (chaveLeitor == null) continue;
                    bool temPesquisa = chaveUsuario.Any(c => c.Provedor == "Tavily");
                    var instrucao = resumo.promptInformações(chaveLeitor.Provedor, item.Modelo, null, temPesquisa);

                    var mensagemInstrucao = new MensagemResumo("system", instrucao, null);
                    mensagens.Insert(mensagens.Count - 1, mensagemInstrucao);

                    try
                    {
                        var resp = await Enviar(item.Endpoint, chaveLeitor.Chave, item.Modelo, mensagens, email, imagem, parar);
                        if (!string.IsNullOrWhiteSpace(resp))
                            return resp;
                    }
                    catch (Exception ex) when (!parar.IsCancellationRequested)
                    {
                        Console.WriteLine($"[{item.Nome} {item.Modelo}: {ex.Message}]");
                    }

                    mensagens.Remove(mensagemInstrucao);
                }

                jaTrocouCodigo = false;
                return "Ocorreu um erro ao trocar para o modelo de código.";
            }
            else if (trocarCodigo)
            {
                if (jaDeuErro)
                {
                    throw new Exception("O modelo escreveu [CODIGO] de novo.");
                }
                jaDeuErro = true;
                mensagens.Insert(mensagens.Count - 1, new MensagemResumo("system", @"O hermes tentou trocar para o modelo de código, mas deu erro", null));
                var erroCodigo = await Enviar(endpoint, chave, modelo, mensagens, email, imagem, parar);
                return erroCodigo;
            }

            if (trocarTexto && !jaTrocou)
            {
                jaTrocouTexto = true;
                trocarTexto = false;

                mensagens.Insert(mensagens.Count - 1, new MensagemResumo("system", @"Você é o modelo de texto do Hermes e foi chamado para assumir esta resposta. 
                Escreva direto o que a última mensagem do usuário pede, com texto natural e bem organizado. Não escreva [TEXTO] e não comente que houve troca de modelo.", null));

                foreach (var item in ListaProvedores.ModelosTexto)
                {
                    var chaveLeitor = chaveUsuario.FirstOrDefault(c => c.Provedor == item.Nome);
                    if (chaveLeitor == null) continue;
                    bool temPesquisa = chaveUsuario.Any(c => c.Provedor == "Tavily");
                    var instrucao = resumo.promptInformações(chaveLeitor.Provedor, item.Modelo, null, temPesquisa);

                    var mensagemInstrucao = new MensagemResumo("system", instrucao, null);
                    mensagens.Insert(mensagens.Count - 1, mensagemInstrucao);

                    try
                    {
                        var resp = await Enviar(item.Endpoint, chaveLeitor.Chave, item.Modelo, mensagens, email, imagem, parar);
                        if (!string.IsNullOrWhiteSpace(resp))
                            return resp;
                    }
                    catch (Exception ex) when (!parar.IsCancellationRequested)
                    {
                        Console.WriteLine($"[{item.Nome} {item.Modelo}: {ex.Message}]");
                    }

                    mensagens.Remove(mensagemInstrucao);
                }

                jaTrocouTexto = false;
                return "Ocorreu um erro ao trocar para o modelo de texto.";
            }
            else if (trocarTexto)
            {
                if (jaDeuErro)
                {
                    throw new Exception("O modelo escreveu [TEXTO] de novo.");
                }
                jaDeuErro = true;
                mensagens.Insert(mensagens.Count - 1, new MensagemResumo("system", @"O hermes tentou trocar para o modelo de texto, mas deu erro", null));
                var erroTexto = await Enviar(endpoint, chave, modelo, mensagens, email, imagem, parar);
                return erroTexto;
            }

            if (trocarPensar && !jaTrocou)
            {
                jaPensou = true;
                trocarPensar = false;

                var pensando = await Pensar(mensagens, email, imagem, parar);
                return pensando;
            }
            else if (trocarPensar)
            {
                if (jaDeuErro)
                {
                    throw new Exception("O modelo escreveu [PENSAR] de novo.");
                }
                jaDeuErro = true;
                mensagens.Insert(mensagens.Count - 1, new MensagemResumo("system", @"O hermes tentou trocar para o modo Pensar, mas deu erro", null));
                var erroTexto = await Enviar(endpoint, chave, modelo, mensagens, email, imagem, parar);
                return erroTexto;
            }

            return respostaApi;

        }
        public async Task<string> Pensar(List<MensagemResumo> mensagens, string email, string? imagem = null, CancellationToken parar = default)
        {
            var chaveUsuario = await cripto.ObterChave(email);
            Respostas = new();

            var usados = new List<string>();
            var falha = new List<string>();

            for (var i = 1; i <= 4; i++)
            {
                var segundos = 30;
                if (i == 4) segundos = 60;

                foreach (var item in ListaProvedores.ModelosTexto)
                {
                    var chaveLeitor = chaveUsuario.FirstOrDefault(c => c.Provedor == item.Nome);
                    if (chaveLeitor == null) continue;

                    if (i != 4 && usados.Contains(item.Modelo)) continue;
                    usados.Add(item.Modelo);

                    if (i == 4 && falha.Contains(item.Modelo)) continue;

                    bool temPesquisa = chaveUsuario.Any(c => c.Provedor == "Tavily");
                    var instrucao = resumo.promptInformações(chaveLeitor.Provedor, item.Modelo, null!, temPesquisa && !jaPesquisou);

                    var mensagemInstrucao = new MensagemResumo("system", instrucao, null);
                    var copia = new List<MensagemResumo>(mensagens);
                    copia.Insert(copia.Count - 1, mensagemInstrucao);

                    if (i == 1)
                    {

                        copia.Insert(copia.Count - 1, new MensagemResumo("system", @"Você é o PRIMEIRO de três conselheiros do Hermes.
                        Sua função é RESOLVER o que a última mensagem do usuário pede, do melhor jeito que você conseguir.
                        1. Comece pela resposta. Se for uma escolha, escolha uma opção e diga o motivo principal.
                        2. Entregue no formato que o pedido pede: um texto pronto, uma conta feita, um plano, uma explicação ou um
                           código completo e funcionando.
                        3. Se o pedido tiver várias partes, responda todas.
                        Se você não tiver certeza do que é algo citado no pedido, como um jogo, uma pessoa ou um produto, ou se a
                        resposta mudar com o tempo, como preços e prazos, use a pesquisa, se ela estiver disponível e ainda não
                        tiver sido feita. Se não estiver, diga o que precisa ser confirmado.
                        Sobre a pessoa, use só o que está na conversa e na memória, e só se isso mudar a resposta. Nunca invente.
                        O tamanho depende do pedido: pergunta simples pede uma ou duas frases.
                        Não se dirija ao usuário nem faça perguntas: quem vai ler é outra IA, que vai montar a resposta final.", null));
                    }
                    else if (i == 2)
                    {
                        copia.Insert(copia.Count - 1, new MensagemResumo("system", @"Você é o SEGUNDO de três conselheiros do Hermes.
                        Sua função é REVISAR O PEDIDO, para a resposta final não errar. Outro conselheiro já cuida de resolver.
                        1. Diga em uma frase o que a última mensagem do usuário realmente quer e em que formato ele espera a
                           resposta.
                        2. Dê a sua resposta em poucas palavras, para comparar com a dos outros.
                        3. Aponte só o que mudaria a resposta: um erro provável, uma informação que costuma ser esquecida, uma
                           palavra com mais de um sentido ou um detalhe do pedido que é fácil ignorar.
                        Seja franco. Se o pedido for simples e não houver nada para apontar, diga isso e pare. Não crie um
                        problema só para ter o que dizer.
                        Sobre a pessoa, use só o que está na conversa e na memória, e só se isso mudar a resposta. Nunca invente.
                        Use no máximo 8 linhas. Não escreva código completo e não peça pesquisa.
                        Não se dirija ao usuário nem faça perguntas: quem vai ler é outra IA, que vai montar a resposta final.", null));

                    }
                    else if (i == 3)
                    {

                        copia.Insert(copia.Count - 1, new MensagemResumo("system", @"Você é o TERCEIRO de três conselheiros do Hermes.
                        Sua função é trazer O QUE UMA RESPOSTA COMUM NÃO TERIA. Outro conselheiro já cuida da resposta básica.
                        Escolha o que ajuda mais na última mensagem do usuário:
                        - se existir mais de um caminho bom, defenda o melhor caminho diferente do óbvio e diga quando ele ganha;
                        - se o caminho for um só, pegue a parte mais difícil do pedido e resolva com detalhes, exemplos ou números;
                        - se for uma conta ou um fato, resolva por outro método e diga se o resultado bate.
                        Se o pedido for simples, uma frase basta.
                        Sobre a pessoa, use só o que está na conversa e na memória, e só se isso mudar a resposta. Nunca invente.
                        Use no máximo 12 linhas. Se precisar de código, escreva só o trecho difícil. Não peça pesquisa.
                        Não se dirija ao usuário nem faça perguntas: quem vai ler é outra IA, que vai montar a resposta final.", null));
                    }
                    else if (i == 4)
                    {
                        copia.Insert(copia.Count - 1, new MensagemResumo("system", @"Você é o Hermes e vai dar a resposta final ao usuário.
                        Três conselheiros já analisaram a última mensagem dele. Use as respostas deles como rascunho.
                        1. Entregue só o que foi pedido, já na primeira frase. Se for para escolher entre opções, escolha uma e
                           diga o motivo principal. Não responda que depende.
                        2. Use o formato que o pedido pede: pergunta simples tem resposta curta, texto pedido vem pronto, plano vem
                           em passos e código vem completo e funcionando.
                        3. Junte o melhor dos três em uma resposta só. Se eles discordarem, fique com o que estiver mais bem
                           explicado. Corte o que for repetido ou não responder ao pedido.
                        4. Avise de um risco só se ele mudar o que a pessoa vai fazer.
                        Não acrescente elogios, pontos a favor, cuidados, próximos passos ou ofertas de ajuda que não foram pedidos.
                        Não divida a resposta em partes por conselheiro e não cite os conselheiros.
                        Fale da vida, dos projetos ou dos objetivos da pessoa só se a pergunta for sobre isso.
                        Não invente fatos. Se algo precisa ser confirmado, avise. Se houver sites, mantenha.
                        Fale direto com o usuário, no tom dele. Não peça pesquisa e não escreva etiquetas como [PENSAR] ou
                        🧠 Função pensar.

                        Respostas dos conselheiros:

                        " + string.Join("\n\n", Respostas), null));
                    }

                    try
                    {
                        var resp = await Enviar(item.Endpoint, chaveLeitor.Chave, item.Modelo, copia, email, imagem, parar, segundos);

                        if (i == 4)
                        {
                            if (!string.IsNullOrWhiteSpace(resp))
                                return resp;
                        }
                        if (!string.IsNullOrWhiteSpace(resp))
                        {
                            Respostas.Add(resp);
                            break;
                        }
                    }
                    catch (Exception ex) when (!parar.IsCancellationRequested)
                    {
                        falha.Add(item.Modelo);
                        Console.WriteLine($"[{item.Nome} {item.Modelo}: {ex.Message}]");
                    }

                }
            }
            jaPensou = false;
            return "Não consegui pensar nessa resposta agora. Tente de novo.";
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
        public async Task<string> ChamarPesquisa(string busca, string email, string endpoint, string chave, string modelo, List<MensagemResumo> mensagens, string? imagem = null, CancellationToken parar = default)
        {
            var chaveUsuario = await cripto.ObterChave(email);
            var chaves = chaveUsuario.FirstOrDefault(c => c.Provedor == "Tavily");
            if (chaves == null) return "Cadastre uma chave do Tavily para realizar pesquisas";

            var provedor = ListaProvedores.VerificarNome(chaves.Provedor);
            if (provedor == null) return "Cadastre uma chave do Tavily para realizar pesquisas";

            var resposta = await Pesquisar(busca, chaves.Chave, provedor.Endpoint);
            if (resposta != "")
            {
                mensagens.Insert(mensagens.Count - 1, new MensagemResumo("system", "A pesquisa já foi feita. Responda agora usando este resultado e não escreva [PESQUISA].\n\nResultado da pesquisa na internet:\n" + resposta, null));

                return await Enviar(endpoint, chave, modelo, mensagens, email, imagem, parar);
            }
            else
            {
                return "Ocorreu um erro ao realizar a pesquisa.";
            }

        }
    }
}