using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Hermes.Api.Contexto
{
    public class ConfigMemoria
    {
        public bool ContextoGeral { get; set; } = false;
        public bool ContextoPasta { get; set; } = true;
        public bool ContextoConversa { get; set; } = true;
        public TimeOnly Horario1 { get; set; } = new TimeOnly(3, 0);
        public TimeOnly Horario2 { get; set; } = new TimeOnly(15, 0);
        public TimeOnly Horario3 { get; set; } = new TimeOnly(21, 0);

        public int limitePalavrasConversa { get; set; } = 400;
        public int limitePalavrasPasta { get; set; } = 500;
        public int limitePalavrasGeral { get; set; } = 300; 
        public int mensagensRecentes  { get; set; } = 15;
    }
}