using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Hermes.Api.Provedores
{
    public record Provedor(string Nome, string? Prefixo, string Endpoint, List<string> Modelos);
    public record ProvedorContexto(string Nome, string Modelo, string Prefixo, string Endpoint);
    public static class ListaProvedores
    {
        public static readonly List<Provedor> Todos = new()
    {
        new("NVIDIA", "nvapi-", "https://integrate.api.nvidia.com/v1", new()),

        new("Groq", "gsk_", "https://api.groq.com/openai/v1", new()),

        new("Gemini", "AIza", "https://generativelanguage.googleapis.com/v1beta/openai", new()),

       new("OpenRouter", "sk-or-", "https://openrouter.ai/api/v1", new()),

        new("OpenAI", "sk-", "https://api.openai.com/v1", new()),

        new("Gemini", "AQ.", "https://generativelanguage.googleapis.com/v1beta/openai", new()),

        new("Mistral", null, "https://api.mistral.ai/v1", new()),

        new("Cerebras", "csk-", "https://api.cerebras.ai/v1", new()),

        new("Pollinations", "sk_", "https://gen.pollinations.ai/v1", new()),

        new("Tavily", "tvly-", "https://api.tavily.com/search", new()),
    };
        public static readonly List<ProvedorContexto> ModelosContexto = new()
{
    new("Groq",       "openai/gpt-oss-20b",                    "gsk_",   "https://api.groq.com/openai/v1"),
    new("Gemini",     "gemini-3.5-flash-lite",                 "AQ.",    "https://generativelanguage.googleapis.com/v1beta/openai"),
    new("NVIDIA",     "google/gemma-3-12b-it",                 "nvapi-", "https://integrate.api.nvidia.com/v1"),
    new("OpenRouter", "google/gemma-4-26b-a4b-it:free",        "sk-or-", "https://openrouter.ai/api/v1"),
    new("OpenAI",     "gpt-4o-mini",                           "sk-",    "https://api.openai.com/v1"),
};
        public static readonly List<string> ModelosImagem = new()
{
    "flux",
    "zimage",
    "klein",
    "qwen-image",
    "wan-image",
    "gptimage",
    "gptimage-large",
    "kontext",
};
        public static readonly List<ProvedorContexto> ModelosLeitor = new()
{
    new("Gemini",       "gemini-3.5-flash-lite",                     "AQ.",  "https://generativelanguage.googleapis.com/v1beta/openai"),
    new("Groq",         "meta-llama/llama-4-scout-17b-16e-instruct", "gsk_", "https://api.groq.com/openai/v1"),
    new("Pollinations", "openai",                                    "sk_",  "https://gen.pollinations.ai/v1"),
};

        public static readonly List<string> ModelosFora = new()
        {
         "embed",
         "tts",
         "audio",
         "whisper",
         "transcribe",
         "realtime",
         "live",
         "image",
         "imagen",
         "veo",
         "dall-e",
         "guard",
         "moderation",
         "rerank",
         "reward",
         "aqa",
         "1.0",
         "1.5",
         "2.0",
         "exp",
         "preview",
         "customtools",
         "nano-banana",
         "latest",
         "2.5",
         "1.1",
         "ocr",
         "voxtral",
         "vibe",
        };
        public static Provedor? Encontrar(string chave)
        {
            return Todos.FirstOrDefault(p => p.Prefixo != null && chave.StartsWith(p.Prefixo));
        }
        public static Provedor? VerificarNome(string nome)
        {
            return Todos.FirstOrDefault(p => p.Nome == nome);
        }
        public static List<string> EncontrarProvedorSemPrefixo()
        {
            var provedores = Todos.Where(p => p.Prefixo == null);
            return provedores.Select(p => p.Nome).ToList();
        }
        public static ProvedorContexto? EncontrarContexto(string chave)
        {
            return ModelosContexto.FirstOrDefault(p => chave.StartsWith(p.Prefixo));
        }
        public static bool ModelosDescartados(string modelos)
        {
            return ModelosFora.Any(p => modelos.Contains(p));
        }

    }

}