using Hermes.Api;
using Hermes.Api.Services;
using Hermes.Api.Provedores;
using Npgsql;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Diagnostics;
using Microsoft.AspNetCore.Http.HttpResults;
using Hermes.Api.Contexto;
using Microsoft.Extensions.Caching.Memory;
using Hermes.Api.ModoCaduceu;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://127.0.0.1:5500", "https://hermes-ia-chat.netlify.app", "https://hermes-b1r.pages.dev")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .WithExposedHeaders("X-Conversa-Id"));
});
var connectionString = builder.Configuration.GetConnectionString("Hermes")
    ?? throw new InvalidOperationException("Connection string 'Hermes' não encontrada.");

builder.Services.AddSingleton(NpgsqlDataSource.Create(connectionString));
builder.Services.AddScoped<UsuarioServices>();
builder.Services.AddScoped<EmailService>();
builder.Services.AddScoped<ConversaServices>();
builder.Services.AddScoped<ChaveServices>();
builder.Services.AddScoped<TokenServices>();
builder.Services.AddScoped<OpenAiServices>();
builder.Services.AddScoped<ContextoServices>();
builder.Services.AddScoped<ConfigMemoria>();
builder.Services.AddScoped<MemoriaServices>();
builder.Services.AddScoped<RegrasResumo>();
builder.Services.AddScoped<CaduceuServices>();
builder.Services.AddMemoryCache();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opcoes =>
    {
        opcoes.MapInboundClaims = false;
        opcoes.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Chave"]!))
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.UseHttpsRedirection();

app.MapPost("/api/usuarios", async (CadastroRequest dados, UsuarioServices usuarios) =>
    {
        try
        {
            string email = dados.Email;

            var senhaHash = hashSenha.CriaHash(dados.Senha);
            var id_usuario = await usuarios.CriarCadastro(senhaHash, dados.Nome, email);

            return Results.Ok();
        }
        catch (PostgresException ex)
        {
            if (ex.SqlState == "23505")
            {
                return Results.Conflict();
            }
            throw;
        }
    });

app.MapPost("/api/auth/login", async (LoginRequest dados, UsuarioServices usuarios, TokenServices tokens) =>
    {
        try
        {
            string email = dados.Email;

            bool resultado = await usuarios.RealizarLogin(dados.Senha, email);

            if (resultado)
            {
                string token = tokens.GerarToken(email);
                return Results.Ok(new { token });
            }
            else
            {
                return Results.Unauthorized();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return Results.Problem();
        }
    });
app.MapPost("/api/auth/verificar-codigo", async (VerificarCodigo dados, UsuarioServices usuarios) =>
    {
        try
        {
            string email = dados.Email;

            if (dados.tipo != "verificar_email" && dados.tipo != "redefinir_senha")
            {
                return Results.BadRequest();
            }
            bool resultado = await usuarios.VerificarCodigo(email, dados.Codigo, dados.tipo);

            if (resultado)
            {
                return Results.Ok();
            }
            else
            {
                return Results.Unauthorized();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            return Results.Problem(ex.Message);
        }

    });
app.MapPost("/api/auth/enviar-codigo", async (VerificarCodigo dados, UsuarioServices usuarios, EmailService email) =>
    {
        try
        {
            string Email = dados.Email;

            var codigo = await usuarios.CriarCodigo(Email, dados.tipo);

            if (codigo != null)
            {
                await email.EnviarCodigo(Email, codigo);
            }

            return Results.Ok();

        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            return Results.Problem(ex.Message);
        }

    });
app.MapPost("/api/auth/redefinir-senha", async (RedefinirSenha dados, UsuarioServices usuarios) =>
    {
        try
        {
            string email = dados.Email;

            if (dados.tipo != "verificar_email" && dados.tipo != "redefinir_senha")
            {
                return Results.BadRequest();
            }
            if (string.IsNullOrWhiteSpace(dados.Senha) || dados.Senha.Length < 8)
            {
                return Results.BadRequest();
            }

            bool resultado = await usuarios.VerificarCodigo(email, dados.Codigo, "redefinir_senha");

            if (resultado)
            {
                await usuarios.RedefinirSenha(dados.Senha, email);
                return Results.Ok();
            }
            else
            {
                return Results.Unauthorized();
            }

        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            return Results.Problem(ex.Message);
        }

    });

app.MapPost("/api/auth/chat-bot/buscar", async (ClaimsPrincipal usuario, EnviarMensagem dados, UsuarioServices usuarios, ConversaServices conversa) =>
{
    try
    {
        string email = usuario.FindFirst("email")!.Value;
        var perfilUsuario = await usuarios.BuscarPerfil(email);

        // 1. Conversa: cria uma nova ou confere se a antiga é do usuário
        int? conversaId = dados.idConversa;
        conversa.IdConversa = conversaId;
        if (conversa.IdConversa == null)
        {
            if (dados.ModoCaduceu)
            {
                conversaId = await conversa.CriarConversa("Nova conversa", email, "caduceu", "Caduceu");
            }
            else
            {
                conversaId = await conversa.CriarConversa("Nova conversa", email, dados.Modelo, dados.Provedor);
            }
            conversa.IdConversa = conversaId;
        }
        else if (!await conversa.ConversaPertence(conversa.IdConversa.Value, email))
        {
            return Results.NotFound("Conversa não encontrada.");
        }

        return Results.Ok(conversa.IdConversa);



    }
    catch (Exception ex)
    {
        Console.WriteLine(ex);
        return Results.Problem(ex.Message);
    }

}).RequireAuthorization();
app.MapPost("/api/auth/chat-bot", async (ClaimsPrincipal usuario, EnviarMensagem dados, UsuarioServices usuarios,
ConversaServices conversa, ChaveServices chave, OpenAiServices openIA, ContextoServices Contexto, ConfigMemoria config,
MemoriaServices memoria, RegrasResumo resumo, HttpContext httpContext, CaduceuServices caduceu) =>
    {
        try
        {
            int tentativas = 0;
            string resposta = "";
            string resumoConversa = "";
            string resumoPasta = "";
            string resumoGeral = "";
            string resumoParaIA = "";
            bool conversaNova = true;

            string email = usuario.FindFirst("email")!.Value;
            var perfilUsuario = await usuarios.BuscarPerfil(email);

            var infoConfig = await config.BuscarConfig(email);
            if (infoConfig != null)
                config.AlimentarConfig(infoConfig);


            int? conversaId = dados.idConversa;


            if (conversaId == null)
            {
                if (dados.ModoCaduceu)
                {
                    conversaId = await conversa.CriarConversa("Nova conversa", email, "caduceu", "Caduceu");
                }
                else
                {
                    conversaId = await conversa.CriarConversa("Nova conversa", email, dados.Modelo, dados.Provedor);
                }
                conversa.IdConversa = conversaId;
            }
            else if (!await conversa.ConversaPertence(conversaId.Value, email))
            {
                return Results.NotFound("Conversa não encontrada.");
            }

            var mensagem = await conversa.ListarMensagens(conversaId.Value);
            if (mensagem.Count > 0)
            {
                conversaNova = false;
            }

            // 2. Qual modelo e provedor essa conversa usa
            var infoModelo = await conversa.buscarModelo(conversaId.Value);
            if (infoModelo == null)
                return Results.NotFound("Conversa não encontrada.");

            string apiKey = "";
            string enderecoProvedor = "";

            var chaveUsuario = await chave.ObterChave(email);

            if (!dados.ModoCaduceu)
            {
                // 3. A chave desse provedor
                var chaveCerta = chaveUsuario.FirstOrDefault(c => c.Provedor == infoModelo.Provedor);
                if (chaveCerta == null)
                    return Results.BadRequest($"Essa conversa usa {infoModelo.Provedor}, e você não tem uma chave dele salva. Cadastre a chave de novo nas [Configurações](configuracoes.html) ou comece uma conversa nova com outro modelo.");
                apiKey = chaveCerta.Chave;

                // 4. O endereço do provedor
                var provedor = ListaProvedores.VerificarNome(chaveCerta.Provedor);
                if (provedor == null)
                    return Results.BadRequest("Chave não reconhecida.");
                enderecoProvedor = provedor.Endpoint;
            }


            // 5. Instrução + histórico
            bool temPesquisa = chaveUsuario.Any(c => c.Provedor == "Tavily");
            string instrucao = resumo.promptInformações(infoModelo.Provedor, infoModelo.Modelo, perfilUsuario.Nome, temPesquisa);

            if (config.ContextoConversa)
            {
                var antigo = await memoria.ContextoAntigo("conversa", conversaId, email, null);
                resumoConversa = antigo?.Texto ?? "";
            }
            if (config.ContextoPasta)
            {
                var antigo = await memoria.ContextoAntigo("pasta", null, email, infoModelo.Provedor);
                resumoPasta = antigo?.Texto ?? "";
            }
            if (config.ContextoGeral)
            {
                var antigo = await memoria.ContextoAntigo("geral", null, email, null);
                resumoGeral = antigo?.Texto ?? "";
            }

            if (resumoConversa != "")
                resumoParaIA += $"[Resumo do começo desta conversa] \n {resumoConversa} \n";
            if (resumoPasta != "")
                resumoParaIA += $"[Resumo das outras conversas do usuário com este provedor] \n {resumoPasta}\n";
            if (resumoGeral != "")
                resumoParaIA += $"[Quem é o usuário: perfil feito pelo Hermes a partir de todas as conversas]\n {resumoGeral} \n";
            if (resumoParaIA != "")
                instrucao += "\n\nMEMÓRIA (resumos que o próprio Hermes fez das conversas do usuário):\n" + resumoParaIA;
            httpContext.Response.Headers["X-Conversa-Id"] = conversaId.ToString();
            bool semCredito = false;
            bool limiteMinuto = false;
            do
            {
                try
                {
                    string endpoint = enderecoProvedor; ;
                    string modelo = infoModelo.Modelo;
                    if (dados.Imagem != null)
                    {

                        foreach (var item in ListaProvedores.ModelosLeitor)
                        {
                            var chaveLeitor = chaveUsuario.FirstOrDefault(c => c.Provedor == item.Nome);
                            if (chaveLeitor == null) continue;

                            endpoint = item.Endpoint;
                            modelo = item.Modelo;
                            apiKey = chaveLeitor.Chave;
                            break;
                        }

                    }


                    var contexto = await conversa.ListarMensagens(conversaId.Value);
                    contexto.Add(new MensagemResumo("user", dados.Mensagem, null));
                    contexto.Insert(0, new MensagemResumo("system", instrucao, null));

                    if (!dados.ModoCaduceu)
                    {
                        await foreach (var pedaco in openIA.Enviar(endpoint, apiKey, modelo, contexto, email, dados.Imagem, httpContext.RequestAborted))
                        {
                            resposta += pedaco;
                            await httpContext.Response.WriteAsync(pedaco);
                            await httpContext.Response.Body.FlushAsync();

                        }
                    }
                    else if (dados.ModoCaduceu)
                    {
                        foreach (var item in ListaProvedores.ModelosLeves)
                        {
                            var chaveLeitor = chaveUsuario.FirstOrDefault(c => c.Provedor == item.Nome);
                            if (chaveLeitor == null) continue;

                            var mensagemInstrucao = new MensagemResumo("system", instrucao, null);

                            try
                            {
                                var resp = await caduceu.Enviar(item.Endpoint, chaveLeitor.Chave, item.Modelo, contexto, email, dados.Imagem, httpContext.RequestAborted);
                                if (!string.IsNullOrWhiteSpace(resp))
                                    resposta = resp;

                                if (!string.IsNullOrWhiteSpace(resposta))
                                {

                                    await httpContext.Response.WriteAsync(resposta);
                                    break;
                                }
                            }
                            catch (Exception ex) when (!httpContext.RequestAborted.IsCancellationRequested)
                            {
                                Console.WriteLine($"[{item.Nome} {item.Modelo}: {ex.Message}]");
                            }


                        }
                        if (string.IsNullOrWhiteSpace(resposta))
                            throw new Exception("Nenhum modelo leve respondeu.");
                    }


                }
                catch (OperationCanceledException) when (httpContext.RequestAborted.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    tentativas++;
                    Console.WriteLine(ex.Message);

                    // 402 = o provedor quer crédito: tentar de novo não resolve
                    if (ex.Message.Contains("O provedor recusou (402)"))
                        semCredito = true;
                    // 429 = bateu o limite do provedor: repetir agora só gasta mais
                    else if (ex.Message.Contains("O provedor recusou (429)"))
                        limiteMinuto = true;
                    else
                        await Task.Delay(2000);
                }

            } while (tentativas <= 2 && resposta == "" && !semCredito && !limiteMinuto);
            if (resposta != "")
            {
                string textoSalvo = dados.Imagem != null ? "🖼️ Imagem enviada\n\n" + dados.Mensagem : dados.Mensagem;
                await conversa.SalvarMensagem(conversaId.Value, "user", textoSalvo);

                string respostaSalva = "";
                if (openIA.Pesquisou || caduceu.Pesquisou)
                {
                    respostaSalva += "🔎 Pesquisou na internet\n\n";
                }
                if (caduceu.jaPensou)
                {
                    respostaSalva += "🧠 Função pensar\n\n";
                }
                if (caduceu.jaTrocouCodigo)
                {
                    respostaSalva += "💻 Modelo código\n\n";
                }
                if (caduceu.jaTrocouTexto)
                {
                    respostaSalva += "📝 Modelo texto\n\n";
                }

                respostaSalva += resposta;

                await conversa.SalvarMensagem(conversaId.Value, "model", respostaSalva);

                foreach (var nome in resumo.PrioridadeResumo)
                {
                    try
                    {
                        var chaves = chaveUsuario.FirstOrDefault(c => c.Provedor == nome);
                        if (chaves == null) continue;

                        var modelo = ListaProvedores.EncontrarContexto(chaves.Chave);
                        if (modelo == null) continue;
                        if (conversaNova)
                        {
                            var Titulo = await Contexto.GerarTitulo(modelo.Endpoint, chaves.Chave, modelo.Modelo, dados.Mensagem, resposta, email, conversaId.Value);
                            if (Titulo)
                                break;
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex);

                    }
                }

                try
                {
                    if (config.ContextoConversa)
                        await Contexto.GerarResumo("conversa", conversaId, email, null);
                    if (config.ContextoPasta)
                        await Contexto.GerarResumo("pasta", null, email, infoModelo.Provedor);
                    if (config.ContextoGeral)
                        await Contexto.GerarResumo("geral", null, email, null);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[resumo falhou: {ex.Message}]");
                }
                return Results.Empty;
            }
            else
            {
                if (dados.idConversa == null)
                {
                    await conversa.DeletarConversa(conversaId.Value, email);
                }
                if (semCredito)
                    return Results.BadRequest("O provedor recusou por falta de crédito. Esse modelo pode ser pago, ou o crédito da sua conta nesse provedor acabou. Escolha outro modelo ou confira o seu crédito no site do provedor.");

                if (limiteMinuto)
                    return Results.BadRequest("Você bateu o limite de uso desse provedor. Espere um minuto e tente de novo. Se continuar, o limite do dia pode ter acabado: escolha um modelo de outro provedor. Pra gastar menos, diminua as mensagens recentes ou desligue algum resumo nas [Configurações](configuracoes.html).");

                return Results.BadRequest("A API deu problema ao retornar a mensagem, tente novamente mais tarde.");

            }

        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            if (httpContext.Response.HasStarted)
                return Results.Empty;
            return Results.Problem(ex.Message);
        }

    }).RequireAuthorization();
app.MapPost("/api/conversas", async (ClaimsPrincipal usuario, EnviarMensagem dados, UsuarioServices usuarios, ConversaServices conversa) =>
    {
        try
        {
            string email = usuario.FindFirst("email")!.Value;

            var ListarHistorico = await conversa.ListarHistorico(email);

            return Results.Ok(ListarHistorico);

        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            return Results.Problem(ex.Message);
        }

    }).RequireAuthorization();
app.MapPost("/api/conversas/opcoes/conversa", async (ClaimsPrincipal usuario, AcaoConversa dados, ConversaServices conversa) =>
{
    try
    {
        bool resposta = false;
        string email = usuario.FindFirst("email")!.Value;

        int? conversaId = dados.idConversa;
        if (conversaId == null)
            return Results.BadRequest();


        if (dados.acao == "apagar")
        {
            resposta = await conversa.ApagarConversa(conversaId.Value, email);
        }
        else if (dados.acao == "renomear" && !string.IsNullOrWhiteSpace(dados.novoTitulo))
        {
            resposta = await conversa.RenomearConversa(conversaId.Value, email, dados.novoTitulo!);
        }

        if (resposta != false)
            return Results.Ok();

        return Results.BadRequest("Ocorreu um erro, tente novamente.");

    }
    catch (Exception ex)
    {
        Console.WriteLine(ex);
        return Results.Problem(ex.Message);
    }

}).RequireAuthorization();
app.MapPost("/api/conversas/opcoes/mensagem", async (ClaimsPrincipal usuario, AcaoMensagem dados, ConversaServices conversa) =>
{
    try
    {
        bool resposta = false;
        string email = usuario.FindFirst("email")!.Value;

        long? mensagemId = dados.idMensagem;
        if (mensagemId == null)
            return Results.BadRequest();

        resposta = await conversa.ApagarMensagem(mensagemId.Value, email);

        if (resposta != false)
            return Results.Ok();

        return Results.BadRequest("Ocorreu um erro, tente novamente.");

    }
    catch (Exception ex)
    {
        Console.WriteLine(ex);
        return Results.Problem(ex.Message);
    }

}).RequireAuthorization();
app.MapPost("/api/conversas/abrir", async (ClaimsPrincipal usuario, EnviarMensagem dados, ConversaServices conversa) =>
{
    try
    {
        string email = usuario.FindFirst("email")!.Value;

        int? conversaId = dados.idConversa;
        if (conversaId == null)
        {
            return Results.Unauthorized();
        }
        var Mensagens = await conversa.TodasMensagens(conversaId.Value, email);

        return Results.Ok(Mensagens);

    }
    catch (Exception ex)
    {
        Console.WriteLine(ex);
        return Results.Problem(ex.Message);
    }

}).RequireAuthorization();

app.MapPost("/api/chaves", async (ClaimsPrincipal usuario, ApiKey dados, ChaveServices chave, IMemoryCache cache) =>
{
    try
    {
        string finalChave = "";
        string email = usuario.FindFirst("email")!.Value;
        var provedor = ListaProvedores.Encontrar(dados.apiKey);
        if (string.IsNullOrWhiteSpace(dados.apiKey) || dados.apiKey.Length < 20)
            return Results.BadRequest("Chave inválida.");

        cache.Remove("modelos:" + email);
        if (provedor == null)
        {
            var provedores = ListaProvedores.EncontrarProvedorSemPrefixo();
            bool resposta = provedores.Contains(dados.provedor!);

            if (resposta == false)
                return Results.BadRequest("Chave inválida.");
            else
                finalChave = await chave.SalvarChave(dados.apiKey, email, dados.provedor!);
            return Results.Ok(new { finalChave });

        }

        finalChave = await chave.SalvarChave(dados.apiKey, email, provedor.Nome);
        return Results.Ok(new { finalChave });
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex);
        return Results.Problem(ex.Message);
    }

}).RequireAuthorization();

app.MapDelete("/api/chaves/{provedor}", async (ClaimsPrincipal usuario, string provedor, ChaveServices chave, IMemoryCache cache) =>
{
    try
    {
        string email = usuario.FindFirst("email")!.Value;
        bool apagou = await chave.ApagarChave(email, provedor);
        cache.Remove("modelos:" + email);

        if (apagou)
            return Results.Ok();
        else
            return Results.NotFound("Você não tem uma chave salva desse provedor.");
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex);
        return Results.Problem(ex.Message);
    }

}).RequireAuthorization();

app.MapPost("/api/chaves/provedores", (ApiKey dados) =>
{
    try
    {
        var provedor = ListaProvedores.Encontrar(dados.apiKey);
        if (provedor == null)
        {
            return Results.Ok(ListaProvedores.EncontrarProvedorSemPrefixo());
        }

        return Results.Ok(provedor.Nome);
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex);
        return Results.Problem(ex.Message);
    }

}).RequireAuthorization();

app.MapPost("/api/usuario/perfil/buscar", async (ClaimsPrincipal usuario, UsuarioServices usuarios) =>
{
    try
    {
        string email = usuario.FindFirst("email")!.Value;
        var perfil = await usuarios.BuscarPerfil(email);

        if (perfil.FotoURL == null)
            return Results.Ok(new { perfil.Nome });
        else
            return Results.Ok(new { perfil.Nome, perfil.FotoURL });

    }
    catch (Exception ex)
    {
        Console.WriteLine(ex);
        return Results.Problem(ex.Message);
    }

}).RequireAuthorization();
app.MapPost("/api/usuario/perfil/salvar", async (ClaimsPrincipal usuario, UsuarioServices usuarios, AtualizarPerfil perfil) =>
{
    try
    {
        string email = usuario.FindFirst("email")!.Value;

        bool perfilAlterado = await usuarios.AlterarFoto(perfil.fotoURL, email, perfil.nome);
        if (!perfilAlterado)
            return Results.BadRequest("Ocorreu um problema, tente novamente");


        return Results.Ok();
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex);
        return Results.Problem(ex.Message);
    }

}).RequireAuthorization();
app.MapGet("/api/modelos", async (ClaimsPrincipal usuario, UsuarioServices usuarios, ChaveServices chave, OpenAiServices openAi, IMemoryCache cache) =>
{
    try
    {
        List<Provedor> provedores = new List<Provedor>();
        string email = usuario.FindFirst("email")!.Value;


        if (cache.TryGetValue("modelos:" + email, out List<Provedor>? guardado))
        {
            return Results.Ok(new { provedores = guardado });
        }

        var chaves = await chave.ObterChave(email);
        bool algumFalhou = false;

        foreach (var item in chaves)
        {
            var Provedores = ListaProvedores.VerificarNome(item.Provedor);
            if (Provedores == null)
                continue;

            if (Provedores.Nome == "Tavily")
            {
                provedores.Add(Provedores);
                continue;
            }
            if (Provedores.Nome == "Cloudflare")
            {
                provedores.Add(Provedores);
                continue;
            }
            List<string>? modelos = null;
            try
            {
                modelos = await openAi.ListarModelos(Provedores.Endpoint, item.Chave);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[modelos do {Provedores.Nome}: {ex.Message}]");
            }

            if (modelos == null)
            {
                algumFalhou = true;
                provedores.Add(Provedores);
                continue;
            }

            List<string> modelosAceitos = new List<string>();
            foreach (var modelo in modelos)
            {
                var testeModelos = ListaProvedores.ModelosDescartados(modelo);
                if (testeModelos == false)
                {
                    modelosAceitos.Add(modelo);
                }
            }
            ;
            var modelosProvedores = Provedores with { Modelos = modelosAceitos };
            provedores.Add(modelosProvedores);
        }
        // se algum provedor falhou, guarda por pouco tempo pra ele poder voltar logo
        cache.Set("modelos:" + email, provedores, algumFalhou ? TimeSpan.FromMinutes(2) : TimeSpan.FromHours(6));
        return Results.Ok(new { provedores });
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex);
        return Results.Problem(ex.Message);
    }

}).RequireAuthorization();
app.MapPost("/api/config/salvar", async (ClaimsPrincipal usuario, UsuarioServices usuarios, Config novaConfig, ConfigMemoria config) =>
{
    try
    {
        string email = usuario.FindFirst("email")!.Value;

        var resposta = await config.SalvarConfig(email, novaConfig);
        if (!resposta)
            return Results.BadRequest("Ocorreu um erro ao salvar, tente novamente");

        return Results.Ok();
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex);
        return Results.Problem(ex.Message);
    }

}).RequireAuthorization();

app.MapPost("/api/config/buscar", async (ClaimsPrincipal usuario, UsuarioServices usuarios, ConfigMemoria config) =>
{
    try
    {
        string email = usuario.FindFirst("email")!.Value;
        var infoConfig = await config.BuscarConfig(email);

        if (infoConfig == null)
            infoConfig = new ConfigMemoria.ConfiguracaoMemoria(false, true, true, 400, 500, 300, 15);

        return Results.Ok(infoConfig);
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex);
        return Results.Problem(ex.Message);
    }

}).RequireAuthorization();
app.MapPost("/api/audio", async (ClaimsPrincipal usuario, IFormFile audio, ChaveServices chave, OpenAiServices openAi) =>
{
    try
    {
        string email = usuario.FindFirst("email")!.Value;

        var chaveUsuario = await chave.ObterChave(email);
        var chaves = chaveUsuario.FirstOrDefault(c => c.Provedor == "Groq");
        if (chaves == null) return Results.BadRequest();

        var audioTranscrito = await openAi.Transcrever(chaves.Chave, audio);
        return Results.Ok(new { audioTranscrito });
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex);
        return Results.Problem(ex.Message);
    }

}).RequireAuthorization().DisableAntiforgery();
app.MapPost("/api/imagem", async (ClaimsPrincipal usuario, ChaveServices chave, OpenAiServices openAi, GerarImagem img) =>
{
    try
    {
        var imagem = "";
        string email = usuario.FindFirst("email")!.Value;

        var chaveUsuario = await chave.ObterChave(email);
        var chavesPolli = chaveUsuario.FirstOrDefault(c => c.Provedor == "Pollinations");
        var chavescloudflare  = chaveUsuario.FirstOrDefault(c => c.Provedor == "Cloudflare");
        if (chavesPolli == null && chavescloudflare == null) return Results.BadRequest("Você precisa cadastrar uma chave do Pollinations ou do CloudFlare.");

      

        if (chavescloudflare != null)
        {
            try
            {
                var partes = chavescloudflare.Chave.Split(':');
                imagem = await openAi.GerarImagemCloudFlare(partes[0], "flux-1-schnell", img.Prompt, partes[1]);
            }
            catch (Exception ex)
            {
                System.Console.WriteLine(ex.Message);
            }
        }
        if (imagem == "" && chavesPolli != null)
        {
            foreach (var modelo in ListaProvedores.ModelosImagem)
            {
                try
                {
                    imagem = await openAi.GerarImagemPolli(chavesPolli.Chave, modelo, img.Prompt);
                    break;
                }
                catch (Exception ex)
                {
                    System.Console.WriteLine(ex.Message);
                }
            }
        }

        if (imagem == "")
            return Results.Problem("Nenhum modelo conseguiu gerar a imagem.");


        return Results.Ok(new { imagem });
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex);
        return Results.Problem(ex.Message);
    }

}).RequireAuthorization();
app.MapDelete("/api/usuario/perfil/apagar", async (ClaimsPrincipal usuario, ConversaServices conversa) =>
{
    try
    {
        string email = usuario.FindFirst("email")!.Value;
        bool ApagarConta = await conversa.ApagarConta(email);

        if (ApagarConta)
            return Results.Ok();
        else
            return Results.BadRequest("Ocorreu um erro ao apagar conta");
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex);
        return Results.Problem(ex.Message);
    }

}).RequireAuthorization();

app.Run();