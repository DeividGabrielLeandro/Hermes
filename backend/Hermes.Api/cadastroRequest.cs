using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public record CadastroRequest(string Nome, string Email, string Senha);

public record LoginRequest(string Email, string Senha);
public record VerificarCodigo(string Email, string Codigo, string tipo);
public record RedefinirSenha(string Codigo, string Email, string Senha, string tipo);
public record EnviarMensagem(string Mensagem, string Email, int? idConversa, string Modelo, string Provedor, string? Imagem, bool ModoCaduceu);
public record ApiKey(string apiKey, string email, string modelo, string? provedor);
public record AcaoConversa(string acao, string email, int idConversa, string? novoTitulo);
public record AcaoMensagem(long idMensagem, string? MensagemEditada);
public record AtualizarPerfil(string fotoURL, string nome);
public record GerarImagem(string Prompt, string? Modelo);
public record Config(bool ContextoGeral, bool ContextoPasta, bool ContextoConversa, int LimitePalavrasConversa, int LimitePalavrasPasta,
        int LimitePalavrasGeral, int MensagensRecentes);


