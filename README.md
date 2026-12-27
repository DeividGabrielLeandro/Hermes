<p align="center">
  <img src="docs/icone.png" alt="Ícone do Hermes" width="120">
</p>

<h1 align="center">HERMES</h1>

<p align="center">
  <strong>Um mensageiro entre você e a inteligência artificial.</strong><br>
  Converse com várias IAs num só lugar, com as suas próprias chaves de API e com as suas conversas guardadas com segurança.
</p>

<p align="center">
  <img alt="Versão 3.0" src="https://img.shields.io/badge/vers%C3%A3o-3.0-D4AF37">
  <img alt="Projeto concluído" src="https://img.shields.io/badge/projeto-conclu%C3%ADdo-2E7D32">
  <img alt=".NET 11" src="https://img.shields.io/badge/.NET-11-512BD4?logo=dotnet&logoColor=white">
  <img alt="ASP.NET Core" src="https://img.shields.io/badge/ASP.NET%20Core-Minimal%20API-512BD4">
  <img alt="C#" src="https://img.shields.io/badge/C%23-239120">
  <img alt="JavaScript" src="https://img.shields.io/badge/JavaScript-F7DF1E?logo=javascript&logoColor=black">
  <img alt="PostgreSQL" src="https://img.shields.io/badge/PostgreSQL-Neon-4169E1?logo=postgresql&logoColor=white">
  <img alt="JWT" src="https://img.shields.io/badge/Auth-JWT-000000?logo=jsonwebtokens&logoColor=white">
  <img alt="Gemini" src="https://img.shields.io/badge/IA-Gemini-8E75B2?logo=googlegemini&logoColor=white">
  <img alt="Groq" src="https://img.shields.io/badge/IA-Groq-F55036">
  <img alt="NVIDIA" src="https://img.shields.io/badge/IA-NVIDIA-76B900?logo=nvidia&logoColor=white">
</p>

<p align="center">
  <a href="https://hermes-b1r.pages.dev"><strong>Abrir o Hermes</strong></a>
  ·
  <a href="#modo-caduceu">Modo Caduceu</a>
  ·
  <a href="#rodando-localmente">Rodar localmente</a>
  ·
  <a href="#roadmap">Roadmap</a>
</p>

> A API está no plano gratuito do Render e "dorme" quando fica parada. Na primeira vez, o login pode levar cerca de 50 segundos.

---

## Telas

<table>
  <tr>
    <td align="center" colspan="2"><img src="docs/gifs/tema.gif" alt="Página inicial do Hermes trocando do tema escuro para o claro" width="760"><br><sub>Página inicial · tema escuro e claro</sub></td>
  </tr>
  <tr>
    <td align="center" colspan="2"><img src="docs/gifs/caduceu.gif" alt="Modo Caduceu sendo aberto e uma mensagem enviada com a etiqueta PENSAR no começo" width="760"><br><sub>Modo Caduceu · a etiqueta <code>[PENSAR]</code> no começo da mensagem obriga o modo</sub></td>
  </tr>
  <tr>
    <td align="center"><img src="docs/gifs/pesquisa.gif" alt="Conversa nova aparecendo no histórico e a pergunta sobre o dólar respondida com pesquisa na internet" width="420"><br><sub>A IA pesquisa na internet quando precisa</sub></td>
    <td align="center"><img src="docs/gifs/codigo.gif" alt="Resposta com tabela e código surgindo palavra por palavra e o título da conversa sendo escrito" width="420"><br><sub>Resposta em tempo real, com tabela e código</sub></td>
  </tr>
  <tr>
    <td align="center"><img src="docs/gifs/imagem.gif" alt="Gerador de imagens mostrando a animação de criação e depois uma pintura do Partenon" width="420"><br><sub>Gerador de imagens</sub></td>
    <td align="center"><img src="docs/gifs/mascote.gif" alt="Mascote do Hermes sendo arrastado e caindo na barra de digitar" width="420"><br><sub>O mascote, que dá para arrastar</sub></td>
  </tr>
</table>

> Gravados com dados de demonstração e respostas reais das IAs. O tempo de espera das respostas foi encurtado. O GIF do modo Caduceu mostra só o começo: a resposta do Pensar pode levar alguns minutos.

---

## Por que o Hermes existe

Hoje, quem usa IA no dia a dia vive pulando de site em site: uma pergunta no ChatGPT, outra no Gemini, outra no Claude ou no Grok. Cada conversa fica presa no site onde começou, e uma IA nunca sabe o que a outra respondeu.

O Hermes nasceu da ideia de **juntar tudo num lugar só**. O nome vem de Hermes, o mensageiro dos deuses gregos, que levava recados entre o Olimpo e o mundo dos homens. Aqui, o Hermes leva as suas mensagens até as IAs e guarda as conversas para você.

O sonho desde o começo era ir além de um chat:

- **Todas as conversas num ponto só**, sem precisar sair de um site para entrar em outro.
- **A IA certa para cada pedido**, sem o usuário precisar conhecer cada modelo.
- **Várias IAs pensando na mesma pergunta**, para chegar a uma resposta melhor, como um conselho.

A versão 3.0 chegou lá, com o [modo Caduceu](#modo-caduceu), e **fecha o projeto**. A ideia de várias IAs trabalhando juntas num mesmo projeto, cada uma com um papel, continua no **Hefesto**, outro projeto da Hyerofania.

A **versão 1.0** foi a base: contas de usuário, chat com o Gemini, histórico de conversas e uma estrutura segura para guardar chaves e mensagens. A **versão 2.0** abriu o Hermes para **vários provedores**: cada conversa pode usar um modelo diferente (Gemini, Groq ou NVIDIA), e o histórico fica separado em pastas por provedor. A **versão 2.5** deu **memória** ao Hermes: a IA lembra do começo de conversas longas e das suas outras conversas com o mesmo provedor, e o chat ficou mais confiável quando um provedor falha. A **versão 2.12** fechou o acabamento: respostas em tempo real, áudio, imagens, **pesquisa na internet**, tela de configurações e um visual novo. A **versão 2.13** deu movimento a ele: a conversa nova aparece na hora, o título se escreve sozinho e o chat, o gerador de imagens e as telas ganharam animações. A **versão 3.0** trouxe o **modo Caduceu**, em que o Hermes escolhe a IA de cada resposta, o botão de parar e o gerador de imagens com o Cloudflare. O caminho completo está no [Roadmap](#roadmap).

## Para quem é

- **Quem usa várias IAs** e quer as conversas organizadas num lugar só.
- **Quem já tem a própria chave de API** e quer usar a IA sem depender do site oficial.
- **Quem se preocupa com privacidade:** as chaves e as conversas ficam criptografadas no banco.

---

## Funcionalidades

### 🔐 Conta

- Cadastro com **verificação de e-mail por código**
- Login com e-mail e senha
- **Recuperação de senha** com código enviado ao e-mail (válido por 15 minutos)
- Sessão protegida por **token JWT**, válida por 7 dias
- **Perfil** com nome e foto
- **Apagar a conta** com todos os dados, direto nas configurações
- Página de **termos de uso e privacidade**, aceita no cadastro

### 💬 Chat

- **[Modo Caduceu](#modo-caduceu):** você só escreve, e o Hermes escolhe a IA que vai responder
- **Vários provedores no mesmo chat:** Gemini, Groq, NVIDIA, OpenRouter, OpenAI, Mistral e Cerebras
- **Lista de modelos automática:** buscada direto em cada provedor, com **favoritos** e filtro no seletor
- **Conversa nova na hora:** ela aparece no histórico assim que a mensagem é enviada, sem esperar a resposta
- **Resposta em tempo real:** o texto surge palavra por palavra, enquanto a IA escreve
- **Botão de parar:** enquanto a IA responde, o botão de enviar vira o de parar
- **Pesquisa na internet:** a própria IA decide quando precisa pesquisar, e a resposta fica guardada com a marca de que ela pesquisou
- **Áudio:** grave pelo microfone e o texto aparece na caixa de mensagem, com uma animação enquanto é transcrito
- **Leitor de imagem:** anexe uma foto e pergunte sobre ela
- **Gerador de imagem:** uma tela própria, com exemplos do que pedir e uma animação enquanto a imagem é criada; depois é só baixar. Usa o Cloudflare e, se ele falhar, o Pollinations
- **Editar e apagar** mensagens, e botão de copiar
- **Escolha do modelo ao começar a conversa**; a conversa fica ligada a ele, e o modelo aparece no topo da tela
- A IA diz qual modelo está usando, responde em português, no mesmo tom do usuário, e sabe o nome dele e a data e a hora de Brasília
- Só fala do Hermes e do criador quando o usuário pergunta
- **Memória em camadas** (veja abaixo): a IA lembra do que já foi conversado, mesmo em conversas longas
- **Mais confiável:** numa conversa com modelo fixo, se o provedor falhar, o Hermes tenta de novo até 3 vezes; se não der, o erro aparece no chat, o botão destrava e o texto volta para a caixa
- Respostas com **Markdown**: títulos, negrito, listas e blocos de código com destaque de sintaxe
- Avisos claros quando falta uma chave, acaba o crédito ou o limite por minuto é atingido
- Envio com **Enter** e quebra de linha com **Shift + Enter**

<a id="modo-caduceu"></a>

### ⚕️ Modo Caduceu

O caduceu é o bastão de Hermes. No topo da barra lateral, clique em **Caduceu** e escreva normalmente, sem escolher um modelo. Uma IA leve e rápida lê a mensagem e decide: responde ela mesma ou passa para um destes modos.

| Etiqueta | O que acontece | Bom para |
|---|---|---|
| *(nenhuma)* | A IA leve responde ou escolhe um dos modos abaixo | O dia a dia: você só escreve |
| `[CODIGO]` | Um modelo forte em programação assume a resposta | Criar, corrigir ou explicar código |
| `[TEXTO]` | Um modelo que escreve melhor assume a resposta | Redação, carta, história ou revisão |
| `[PENSAR]` | Três modelos analisam o pedido separados, e um quarto junta tudo numa resposta só | Decisões e perguntas difíceis, de qualquer assunto |

#### Você também pode obrigar um modo

Normalmente, **a IA escolhe o modo sozinha**. Se você quiser decidir, escreva a etiqueta **no começo da mensagem**. Ela é uma ordem: o Hermes vai direto para aquele modo, mesmo que a pergunta seja simples.

```text
[PENSAR] Vale mais a pena aprender C# ou JavaScript primeiro?
```

Sem o `[PENSAR]`, a IA leve poderia responder essa pergunta sozinha. Com ele, três IAs analisam e uma quarta junta as respostas.

Os outros modos funcionam igual:

```text
[CODIGO] Faça um jogo da velha em HTML, CSS e JavaScript
```

```text
[TEXTO] Escreva um e-mail pedindo uma vaga de estágio
```

- A etiqueta só vale **no começo** da mensagem e **dentro do modo Caduceu**.
- Pode ser em minúscula e com acento: `[pensar]` e `[código]` também funcionam.
- Vale só para aquela mensagem. Na próxima, a IA volta a escolher.
- O `[PENSAR]` demora mais, às vezes alguns minutos, porque são quatro respostas, uma depois da outra.

#### O que mais ele faz

- **Mostra quem respondeu:** a resposta ganha uma marca, como "Pensou", "Modelo código" ou "Modelo texto"
- **Troca de modelo quando um falha:** se um modelo der erro ou não responder, o Hermes tenta o próximo da lista, usando as chaves que você tem
- **Mostra o tempo de espera** enquanto a resposta não chega
- As conversas do modo ficam numa pasta própria no histórico

> No Caduceu, a resposta aparece quando está pronta, e não enquanto é escrita. Quanto mais chaves de provedores diferentes você cadastrar, mais opções ele tem.

### 🧠 Memória

- **Resumo da conversa:** as mensagens que saem da janela das mais recentes (15, por padrão) viram um resumo, então a IA não esquece o começo de conversas longas
- **Resumo da pasta:** um resumo das suas conversas com cada provedor, atualizado até três vezes por dia (0h, 12h e 18h de Brasília)
- **O que a IA sabe sobre você:** um perfil com quem você é, seus projetos, gostos e planos, levado de uma conversa para outra com qualquer IA; começa desligado
- **Tudo configurável:** ligar e desligar cada memória, o tamanho dos resumos e quantas mensagens recentes a IA recebe
- Os resumos são **acumulativos**: o resumo novo junta o antigo com as mensagens novas, guardando decisões, projetos e pendências
- São feitos com as **próprias chaves do usuário**, num modelo rápido de cada provedor, e ficam **criptografados** no banco
- Se o provedor que faz o resumo falhar, o Hermes **tenta o próximo**; se todos falharem, o chat continua normal, com o resumo antigo

### 🗂️ Histórico

- Todas as conversas salvas na barra lateral, **separadas em pastas por provedor**, que abrem e fecham
- Abrir uma conversa antiga e continuar de onde parou
- **Título criado pela IA**, escrito letra por letra no topo e na lista, com opção de renomear e apagar a conversa
- Botão de **nova conversa** e **busca** pelo título
- Barra lateral que pode ser escondida, e que vira gaveta no celular

### 🔑 Chave de API

- Cada usuário cadastra as **próprias chaves**, uma por provedor, na aba Chaves das configurações
- A aba **Chaves aceitas** mostra os provedores disponíveis
- Além das IAs de conversa, aceita **Cloudflare** (gerar imagens), **Pollinations** (conversar e gerar imagens) e **Tavily** (pesquisar na internet)
- A chave do Cloudflare junta dois códigos, separados por dois pontos: `AccountID:token`. O passo a passo está na aba Chaves aceitas
- O Hermes **reconhece o provedor pelo começo da chave** e libera os modelos dele; quando a chave não tem um começo próprio (Mistral e Cloudflare), o usuário escolhe o provedor
- Uma chave nova do mesmo provedor substitui a antiga; o banco não aceita duas do mesmo provedor
- **Apagar uma chave** quando quiser; as conversas continuam salvas
- As chaves são **criptografadas** antes de ir para o banco, e a tela lista os provedores salvos e quantos modelos cada um libera
- **Dica:** cadastre chaves de mais de um provedor. A memória e o modo Caduceu também usam as suas chaves e, se um provedor falhar ou bater o limite grátis, passa para o próximo

### 🎨 Interface

- Identidade visual inspirada na Grécia Antiga: dourado, mármore e a estátua de Hermes
- Tema **escuro** (padrão) e **claro**
- **Animações** nas mensagens, menus, janelas, pastas, botões, configurações, página inicial e login
- **Esqueleto de carregamento:** ao abrir uma conversa já visitada, a tela mostra o formato das mensagens enquanto elas chegam
- **Mascote do Hermes** andando pelo chat, que dá para arrastar e também para desligar
- Layout responsivo para computador e celular

---

## Como funciona uma mensagem

```mermaid
flowchart LR
    A["Você envia<br/>a mensagem"] --> B["API confere<br/>o token JWT"]
    B --> C["Descobre o provedor<br/>e o modelo da conversa"]
    C --> C2["Busca e descriptografa<br/>a chave desse provedor"]
    C2 --> M["Lê os resumos<br/>de memória"]
    M --> D["Monta a instrução, os resumos<br/>e as mensagens recentes"]
    D --> E["API do provedor<br/>(formato OpenAI)"]
    E -->|pediu pesquisa| P["Pesquisa na internet<br/>com a Tavily"]
    P --> E
    E --> T["Resposta aparece na tela<br/>enquanto é escrita"]
    T --> F["Pergunta e resposta<br/>salvas criptografadas"]
    F --> R["Atualiza os resumos,<br/>se for a hora"]
```

No modo Caduceu, o caminho até a resposta é outro:

```mermaid
flowchart LR
    A["Você envia<br/>a mensagem"] --> B{"Começa com<br/>uma etiqueta?"}
    B -->|não| L["IA leve lê<br/>e escolhe"]
    L -->|responde sozinha| R["Resposta"]
    L -->|passa adiante| M{"Qual modo?"}
    B -->|sim| M
    M -->|CODIGO| C["Modelo<br/>de código"]
    M -->|TEXTO| T["Modelo<br/>de texto"]
    M -->|PENSAR| P["Três modelos analisam<br/>e um quarto junta"]
    C --> R
    T --> R
    P --> R
```

## Segurança

| O quê | Como é protegido |
|---|---|
| Senha do usuário | Guardada apenas como **hash** (BCrypt); a senha original não pode ser recuperada |
| Chave de API do usuário | **Criptografada com AES-256-GCM** antes de ir para o banco; só a API descriptografa, na hora de usar |
| Mensagens e títulos das conversas | **Criptografados com AES-256-GCM** no banco; descriptografados só na API |
| Resumos de memória | **Criptografados com AES-256-GCM**, como as mensagens; cada usuário só lê os próprios resumos |
| Identidade nas requisições | **Token JWT** assinado pela API: as rotas do chat sabem quem é o usuário pelo token, e não por um e-mail enviado pelo navegador |
| Acesso às conversas | Ao abrir uma conversa ou mandar mensagem nela, a API confere se ela pertence ao usuário do token |
| Respostas da IA na tela | O HTML é limpo com DOMPurify antes de aparecer, para nenhum código escondido rodar na página |
| Códigos de verificação | Guardados como hash, com validade de 15 minutos e ligados à conta |
| Segredos (banco, chaves, e-mail) | Fora do código: User Secrets no desenvolvimento e variáveis de ambiente em produção |
| Origem das requisições | **CORS** liberado só para o endereço do site |

> Nos planos gratuitos, alguns provedores podem usar o conteúdo enviado para melhorar os próprios produtos; vale conferir os termos de cada um. A criptografia protege as mensagens no banco do Hermes, mas a IA precisa receber o texto para responder.

---

## Tecnologias e ferramentas

| Área | Tecnologia |
|---|---|
| Front-end | HTML, CSS e JavaScript puros |
| Markdown nas respostas | marked, DOMPurify e highlight.js |
| Back-end | C# com ASP.NET Core (Minimal APIs), .NET 11 |
| Banco de dados | PostgreSQL no Neon, com Npgsql |
| Autenticação | JWT Bearer e BCrypt |
| Criptografia | AES-256-GCM (`System.Security.Cryptography`) |
| E-mail | API da Brevo, por HTTPS |
| Inteligência artificial | Gemini, Groq, NVIDIA, OpenRouter, OpenAI, Mistral e Cerebras, todos pelo formato da API da OpenAI, com `HttpClient` |
| Pesquisa na internet | Tavily |
| Áudio e imagem | Whisper (Groq) para transcrever; Cloudflare Workers AI e Pollinations para gerar imagens |
| Hospedagem | Front no Cloudflare Pages · API no Render, com Docker |
| Controle de versão | Git e GitHub |
| Assistente de desenvolvimento | Claude |

### Uso de IA no desenvolvimento

A lógica do Hermes (back-end em C#, banco de dados e JavaScript) foi escrita por mim, incluindo a ideia e a estrutura do modo Caduceu. Usei o Claude como professor e apoio: ele explicou conceitos que eu ainda não conhecia, ajudou a achar erros, fez correções pontuais e escreveu algumas partes mais repetitivas e mecânicas. Os textos das instruções (prompts) do Caduceu foram escritos com ele.

O CSS foi todo escrito pelo Claude, assim como a página de termos de uso, sempre com as minhas decisões e a minha aprovação.

---

## Estrutura do projeto

```text
HERMES
├── frontend/              Site estático (Cloudflare Pages)
│   ├── index.html         Página inicial
│   ├── pages/             Cadastro, login, código, senha, chat, configurações e termos
│   ├── css/               Estilos e temas
│   ├── js/                Um arquivo por tela, o mascote e o config.js (endereço da API)
│   └── images/            Estátua de Hermes e mascote
└── backend/
    └── Hermes.Api/        API em ASP.NET Core (Render)
        ├── Program.cs     Configuração, autenticação e rotas
        ├── Services/
        │   ├── UsuarioServices.cs    Cadastro, login, códigos e senha
        │   ├── ConversaServices.cs   Conversas e mensagens (com criptografia)
        │   ├── ChaveServices.cs      Criptografia AES-GCM e chaves de API
        │   ├── TokenServices.cs      Geração do token JWT
        │   └── EmailServices.cs      Envio dos códigos por e-mail (Brevo)
        ├── Contexto/
        │   ├── ConfigMemoria.cs      Configuração de memória de cada usuário
        │   ├── RegrasResumo.cs       Prioridade de quem resume e os prompts
        │   ├── MemoriaServices.cs    Busca e salva os resumos e as mensagens novas
        │   └── ContextoServices.cs   Gera os resumos com a IA
        ├── ModoCaduceu/
        │   └── CaduceuServices.cs    Escolha do modo, troca de modelo e o Pensar
        ├── Provedores/
        │   ├── ListaProvedores.cs    Provedores aceitos, listas do Caduceu e filtros de modelos
        │   └── OpenAiServices.cs     Envio em streaming, pesquisa, áudio e imagem
        └── Dockerfile     Receita do container para o deploy
```

---

## Decisões técnicas

### Front-end e API separados

O site é só HTML, CSS e JavaScript, e conversa com a API por `fetch`. Os dois ficam em hospedagens diferentes, e o **CORS** da API libera só o endereço do site. Um único `config.js` guarda o endereço da API e escolhe sozinho entre a API local e a de produção, olhando de onde a página foi aberta.

### Memória em camadas

A IA não lembra de nada entre uma pergunta e outra. Na versão 2.0, a API mandava as **últimas 20 mensagens** junto com cada pergunta, e tudo que vinha antes era esquecido. Mandar a conversa inteira não dá: fica caro, lento e passa do limite dos modelos.

A solução foi guardar **resumos** em três camadas, numa tabela só (`memorias`), separadas pelo escopo:

- **Conversa:** atualizada por **quantidade**. Quando há mais mensagens não resumidas do que cabe na janela (15, por padrão), as que saíram da janela entram no resumo, para nenhuma sumir do contexto.
- **Pasta** e **geral:** atualizadas por **horário**, na primeira mensagem depois de um corte (0h, 12h e 18h de Brasília). Os horários ficam em UTC no código, porque o servidor roda em UTC.

Cada resumo guarda **até qual mensagem já foi resumido** (`ultima_mensagem_id`). Assim, o resumo novo é feito só com o resumo antigo e as mensagens novas, sem reler tudo.

Um único método gera os três tipos: o que muda é quais mensagens ele lê, o prompt e o limite de palavras. Foi o que permitiu ligar o resumo geral com três linhas, depois que a conversa e a pasta já funcionavam. E a memória **nunca trava o chat**: se o resumo falhar, a resposta chega normal, com o resumo antigo.

### A IA decide quando pesquisar

A instrução de sistema avisa a IA de que ela pode pesquisar. Quando precisa de uma informação atual, em vez de responder ela escreve `[PESQUISA]` e o que quer buscar. A API percebe essa marca logo no começo da resposta, não mostra ao usuário, pesquisa na Tavily e chama o mesmo modelo de novo, agora com o resultado. É a ideia do *tool calling*, feita à mão, e por isso funciona com modelos que não têm esse recurso.

Para não entrar em repetição, cada mensagem só pode pesquisar uma vez.

### O modo Caduceu

A ideia da pesquisa cresceu e virou o Caduceu. A IA leve recebe a explicação de cada modo e, quando acha que outro modelo responde melhor, escreve só a etiqueta: `[CODIGO]`, `[TEXTO]` ou `[PENSAR]`. A API reconhece a etiqueta, chama o modelo indicado e entrega a resposta dele. Só pode haver **uma troca por mensagem**, para os modelos não ficarem passando o pedido um para o outro.

A escolha é da IA, sem regra fixa. Mas ela pode errar, então a **etiqueta escrita pelo usuário vale mais**: a API confere o começo da mensagem antes de chamar qualquer modelo, tira a etiqueta do texto e vai direto para o modo pedido.

No `[PENSAR]`, cada modelo tem uma função: o primeiro **resolve**, o segundo **revisa o pedido** procurando erros e o terceiro **tenta outro caminho**. O quarto recebe as três respostas e escreve a final.

Cada modo tem uma **lista de modelos em ordem de preferência**. A API pula os provedores de que o usuário não tem chave e, quando um modelo falha, passa para o próximo. No Pensar, há também um limite de tempo para cada modelo, para um que travou não segurar os outros.

### Parar a resposta

Parar só no site não bastava: o servidor continuaria esperando a IA. No site, um `AbortController` cancela a requisição. Na API, um `CancellationToken` percebe que o navegador desistiu e cancela a chamada ao provedor também.

### Resposta em streaming

A API lê a resposta do provedor aos pedaços e repassa cada um na hora, com `IAsyncEnumerable`. Os primeiros caracteres ficam segurados por um instante, só até dar para saber se é uma resposta normal ou um pedido de pesquisa.

### A conversa nasce antes da resposta

Antes, a conversa nova só aparecia no histórico quando a IA começava a responder. Agora existe uma **rota só para criar a conversa**: o site chama ela primeiro, recebe o ID, mostra "Nova conversa" na lista e só então manda a mensagem.

Isso mudou outra parte: a API gerava o título quando a mensagem chegava sem ID, e agora ela sempre chega com um. Por isso, a API passou a olhar se a conversa **já tem mensagens salvas**. Se não tem, é a primeira, e o título é criado depois da resposta.

### Quem faz o resumo

O resumo é feito por um modelo rápido, com a chave do próprio usuário. A API percorre uma **ordem de prioridade** de provedores e usa o primeiro de que o usuário tem chave. Se ele falhar (servidor sobrecarregado, limite grátis, resposta vazia), passa para o próximo.

### Salvar só depois da resposta

Na versão 2.0, a pergunta era salva antes da IA responder. Se o provedor falhasse, ficava uma pergunta sem resposta, que virava duplicada quando o usuário mandava de novo. Agora a API tenta até 3 vezes e só salva a pergunta e a resposta juntas, quando a resposta chega.

### Criptografia em vez de hash para a chave

A senha usa **hash**, porque nunca precisa ser lida de volta: basta comparar. Já a chave de API precisa ser usada a cada mensagem, então ela é **criptografada** com AES-256-GCM. O nonce, a tag de autenticação e o texto cifrado são guardados juntos, em Base64. A chave de criptografia fica só no servidor, nunca no banco nem no código. A mesma lógica protege as mensagens e os títulos das conversas.

### Quem é você: token JWT

No começo, as rotas recebiam o e-mail do usuário no corpo da requisição, e qualquer pessoa que soubesse um e-mail conseguiria pedir as conversas de outra. Com o **JWT**, o login devolve um token assinado com uma chave que só a API conhece. As rotas do chat exigem esse token e leem o e-mail de dentro dele. As rotas de antes do login (cadastro, login e códigos) continuam abertas, porque a pessoa ainda não tem token.

### Um formato só para vários provedores

Cada empresa tem a sua API, mas a maioria aceita o mesmo formato de requisição da OpenAI. Em vez de escrever um código para cada provedor, o Hermes tem uma **lista de provedores** (nome, começo da chave e endereço) e um único serviço que monta a requisição. Para aceitar um provedor novo nesse formato, basta acrescentar uma linha na lista. Os modelos são buscados na API de cada um e guardados em cache por algumas horas, porque os nomes mudam rápido.

### A conversa guarda o modelo

O modelo não fica junto da chave, e sim da **conversa**. Assim, uma chave da NVIDIA serve para vários modelos, e cada conversa lembra com qual deles começou. Ao continuar uma conversa, a API lê o provedor e o modelo dela, busca a chave daquele provedor e manda para o endereço certo.

### Instrução de sistema

Antes do histórico, a API coloca uma mensagem de sistema: a IA diz qual modelo está usando, responde em português, sabe o nome do usuário e a hora, e recebe os resumos de memória, cada um com um título. Essa instrução vai em toda requisição, porque a IA não guarda nada entre uma chamada e outra, mas não é salva no banco.

### Deploy

A API roda num **container Docker** no Render, e os segredos são variáveis de ambiente. O banco é um PostgreSQL na nuvem (Neon), sem nada instalado no computador.

### E-mail por API, e não por SMTP

No começo, os códigos eram enviados pelo SMTP do Gmail. No meu computador funcionava, mas no Render dava *timeout*: o plano gratuito bloqueia as portas de SMTP para evitar spam. A solução foi trocar o envio por uma requisição HTTPS para a API da Brevo, que entrega o e-mail no lugar da API.

---

## Rodando localmente

**Requisitos:** .NET SDK 11 e um banco PostgreSQL (por exemplo, no Neon).

1. Clone o repositório:

   ```bash
   git clone https://github.com/DeividGabrielLeandro/Hermes.git
   ```

2. Configure os segredos na pasta `backend/Hermes.Api`:

   ```bash
   dotnet user-secrets set "ConnectionStrings:Hermes" "SUA_CONNECTION_STRING"
   dotnet user-secrets set "Criptografia:Chave" "CHAVE_BASE64_DE_32_BYTES"
   dotnet user-secrets set "Jwt:Chave" "CHAVE_LONGA_ALEATORIA"
   dotnet user-secrets set "Email:Remetente" "SEU_EMAIL"
   dotnet user-secrets set "Brevo:ChaveApi" "SUA_CHAVE_DA_BREVO"
   ```

3. Rode a API:

   ```bash
   dotnet run
   ```

4. Abra a pasta `frontend` com um servidor local (por exemplo, a extensão Live Server do VS Code). O `config.js` detecta que está rodando localmente e usa a API em `http://localhost:5273`.

---

## Habilidades e o que aprendi

Antes do Hermes, eu programava em C# com banco de dados, mas nunca tinha feito um site nem uma API. Quase tudo daqui eu aprendi construindo este projeto.

### Habilidades usadas

| Habilidade | Como usei no Hermes |
|---|---|
| **HTML e JavaScript** | Todas as telas, formulários, `fetch`, manipulação do DOM, `localStorage`, leitura de streaming e gravação de áudio |
| **ASP.NET Core** | Minimal APIs, injeção de dependência, serviços separados por responsabilidade e User Secrets |
| **PostgreSQL** | Modelagem das tabelas, `JOIN`, subconsultas e várias operações num comando só |
| **Criptografia** | Diferença entre hash e criptografia, AES-256-GCM, nonce e tag de autenticação |
| **Autenticação** | Geração e validação de JWT, rotas protegidas e leitura das claims |
| **Consumo de API** | Vários provedores no formato da OpenAI, histórico, instrução de sistema, montagem de JSON e tratamento de erros |
| **Memória para IA** | Resumos acumulativos em camadas, gatilhos por quantidade e por horário, nova tentativa e troca de provedor quando um falha |
| **Várias IAs juntas** | Um modelo decide quem responde, três analisam, outro junta, e a lista segue quando um falha |
| **Cancelamento** | `AbortController` no site e `CancellationToken` na API |
| **Pesquisa e ferramentas** | A IA pede uma ação, a API executa e devolve o resultado para ela |
| **E-mail** | Envio de códigos pela API da Brevo, depois de descobrir que o Render bloqueia SMTP |
| **Deploy** | Docker, Render, Cloudflare Pages, variáveis de ambiente e CORS |
| **Git e GitHub** | Commits organizados por funcionalidade |

### O que aprendi

- **Fazer front-end e back-end conversarem.** O site manda JSON, a API responde JSON, e cada lado precisa combinar exatamente os nomes dos campos.
- **Pensar em segurança desde o começo.** Colocar o site na internet mostrou que qualquer pessoa pode chamar a API, e que confiar no que o navegador manda é perigoso. No próximo projeto, o token e a configuração de endereço já entram desde a primeira rota.
- **Guardar segredos do jeito certo.** Nenhuma senha ou chave fica no código: tudo vai para os User Secrets ou para as variáveis de ambiente.
- **Fazer a IA usar ferramentas.** A IA só escreve texto; quem age é o código. Entender isso foi o que tornou a pesquisa na internet possível.
- **Colocar um projeto no ar.** Docker, hospedagem, CORS e as diferenças entre rodar no meu computador e na internet.

---

## Roadmap

O Hermes cresceu em estágios, cada um sendo uma versão que já funciona sozinha. Com a v3.0, o projeto está **concluído**.

### ✅ v1.0 — A base
- [x] Contas com verificação de e-mail e recuperação de senha
- [x] Chat com o Gemini, com contexto
- [x] Histórico de conversas, busca e nova conversa
- [x] Chave de API do usuário criptografada
- [x] Mensagens e títulos criptografados
- [x] Login com token JWT
- [x] Site e API no ar

### ✅ v2.0 — Vários provedores
- [x] Gemini, Groq e NVIDIA pelo formato da API da OpenAI
- [x] Uma chave de API por provedor, reconhecida pelo começo da chave
- [x] Escolher o modelo em cada conversa
- [x] Histórico separado em pastas por provedor
- [x] Instrução de sistema: o assistente se apresenta como Hermes e responde em português

### ✅ v2.5 — Memória e confiabilidade
- [x] Nova tentativa automática, erro no chat e salvar só depois da resposta
- [x] Memória em camadas: resumo da conversa, da pasta do provedor e geral
- [x] Resumos acumulativos, criptografados e feitos com a chave do usuário
- [x] Troca de provedor quando o que faz o resumo falha

### ✅ v2.6 a v2.13 — Acabamento
- [x] **v2.6:** renomear e apagar conversas, título criado pela IA e botão de copiar
- [x] **v2.7:** tela de configurações com perfil, memória e chaves
- [x] **v2.8:** lista de modelos automática e página de chaves aceitas
- [x] **v2.9:** editar e apagar mensagens, streaming e mascote
- [x] **v2.10:** transcrição de áudio, leitor e gerador de imagem, e modelos favoritos
- [x] **v2.11:** pesquisa na internet
- [x] **v2.12:** termos de uso, apagar conta, login de 7 dias e visual novo
- [x] **v2.13:** conversa nova na hora, título escrito letra por letra, novo gerador de imagem e animações

### ✅ v3.0 — Várias IAs numa conversa (atual)
- [x] **Modo Caduceu:** uma IA leve responde ou passa para um modelo de código ou de texto, mantendo o contexto
- [x] **Pensar:** três IAs analisam a mesma pergunta e uma quarta junta as respostas
- [x] Etiquetas `[CODIGO]`, `[TEXTO]` e `[PENSAR]` para o usuário obrigar um modo
- [x] No Caduceu, se um modelo falhar, o próximo da lista assume
- [x] Marca de quem respondeu e tempo de espera
- [x] Botão para parar a resposta
- [x] Gerador de imagens com o Cloudflare
- [x] Apagar uma chave de API

A v3.0 fecha o Hermes. A ideia de várias IAs trabalhando juntas, cada uma com um papel, continua em outro projeto da Hyerofania: o **Hefesto**.

### 💡 Ideias que ficaram de fora
- [ ] O Caduceu também criar imagens (hoje, elas ficam na tela do gerador)
- [ ] Trocar de provedor sozinho nas conversas com modelo fixo
- [ ] Importar o histórico exportado do ChatGPT, Gemini e Claude
- [ ] Um agente que responde pelo WhatsApp

---

## Versão

**Versão atual:** `v3.0`<br>
**Status:** concluído e no ar

## Autor

Feito por **Deivid Gabriel Leandro**: [GitHub](https://github.com/DeividGabrielLeandro)

<p align="center">
  <img src="docs/banner.png" alt="Hyerofania · Hermes · C#, .NET, API, banco de dados e JavaScript" width="100%">
</p>
