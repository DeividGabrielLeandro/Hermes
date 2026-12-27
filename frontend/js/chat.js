// Partes deste arquivo, nessa ordem:
// geral, barra lateral, histórico, menu da conversa, perfil, mensagens, menu da mensagem,
// escolha do modelo, favoritos, áudio, gerador de imagem e leitor de imagem.
// Em cada parte: primeiro as variáveis, depois as funções (com o que roda quando a página abre)
// e por último os cliques.

// ============================================================
// Parte geral: o que várias partes do chat usam
// ============================================================
const mensagem = document.getElementById("mensagem");
const painel = document.getElementById("mensagens");
const principal = document.querySelector(".Principal");
const titulo = document.getElementById("tituloConversa");
const email = localStorage.getItem("email");
const token = localStorage.getItem("token");
let idConversa = null;

function sessaoExpirou() {
  localStorage.removeItem("token");
  localStorage.removeItem("email");
  window.location.href = "login.html";
}

// ============================================================
// Parte referente à barra lateral (abrir, fechar e buscar conversa)
// ============================================================
const barraLateral = document.getElementById("ocultarBarraLateral");
const busca = document.getElementById("buscarConversas");

busca.addEventListener("input", () => {
  const termo = busca.value.toLowerCase();
  const itens = document.querySelectorAll("#historico li");

  for (const li of itens) {
    const titulo = li.textContent.toLowerCase();
    li.hidden = !titulo.includes(termo);
  }
});

barraLateral.addEventListener("click", () => {
  principal.classList.toggle("lateral-fechada");
});

principal.addEventListener("click", (evento) => {
  const celular = window.matchMedia("(max-width: 800px)").matches;
  if (celular && evento.target === principal && principal.classList.contains("lateral-fechada")) {
    principal.classList.remove("lateral-fechada");
  }
});

// ============================================================
// Parte referente ao histórico (lista de conversas, abrir conversa e nova conversa)
// ============================================================
const novaConversa = document.getElementById("novaConversa");
const historico = document.getElementById("historico");
historico.classList.add("carregando");

async function criarChat(id, modelo, modoCaduceu) {
  const usuario = {
    idConversa: id,
    modelo: modelo,
    provedor: listaModelos.selectedOptions[0].dataset.provedor,
    modoCaduceu: modoCaduceu,
  };
  const jsonString = JSON.stringify(usuario, null, 2);

  let resposta;
  try {
    resposta = await fetch(API_URL + "/api/auth/chat-bot/buscar", {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
        Authorization: "Bearer " + token,
      },
      body: jsonString,
    });
  } catch (erro) {
    return false;
  }
  if (resposta.status === 200) {
    const novoId = await resposta.json();

    if (idConversa === null && novoId !== null) {
      document.getElementById("provedorApi").textContent = modelo;
    }
    idConversa = novoId;

    carregarHistorico(email);
  }
  if (resposta.status === 401) return sessaoExpirou();
}

const titulosAntigos = {};

async function escreverTitulo(elemento, tituloAntigo, tituloNovo) {
  const conversaDoTitulo = idConversa;
  let tituloAntigoCaracteres = tituloAntigo.length - 1;
  let tituloNovoCaracteres = tituloNovo.length;

  for (let i = tituloAntigoCaracteres; i >= 0; i--) {
    elemento.textContent = tituloAntigo.slice(0, i);
    await new Promise((pronto) => setTimeout(pronto, 35));
    if (elemento === titulo && idConversa !== conversaDoTitulo) return;
  }
  for (let i = 0; i <= tituloNovoCaracteres; i++) {
    elemento.textContent = tituloNovo.slice(0, i);
    await new Promise((pronto) => setTimeout(pronto, 35));
    if (elemento === titulo && idConversa !== conversaDoTitulo) return;
  }
}

async function carregarHistorico(email) {
  const usuario = {
    email: email,
  };
  const jsonString = JSON.stringify(usuario, null, 2);

  const resposta = await fetch(API_URL + "/api/conversas", {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
      Authorization: "Bearer " + token,
    },
    body: jsonString,
  });

  if (resposta.status === 200) {
    const lista = await resposta.json();

    historico.innerHTML = "";
    const pastas = {};
    for (const item of lista) {
      const li = document.createElement("li");
      const botao = document.createElement("button");
      const botaoOpcoes = document.createElement("button");
      botaoOpcoes.className = "botaoOpcoes";
      botaoOpcoes.type = "button";
      botao.className = "conversa";
      botao.type = "button";
      botao.textContent = item.titulo;
      botaoOpcoes.textContent = "...";

      const tituloAntigo = titulosAntigos[item.id];
      if (tituloAntigo && tituloAntigo !== item.titulo) {
        escreverTitulo(botao, tituloAntigo, item.titulo);
      }
      titulosAntigos[item.id] = item.titulo;

      if (item.id === idConversa) {
        if (titulo.textContent !== item.titulo) {
          escreverTitulo(titulo, titulo.textContent, item.titulo);
        }
        botao.classList.add("ativa");
      }

      botao.addEventListener("click", () => {
        if (mensagemEditando) cancelarEdicao.click();
        principal.classList.remove("modoImagem");
        modoImagem = false;
        mensagem.placeholder = "Escreva uma mensagem para o Hermes...";
        titulo.textContent = item.titulo;
        document.getElementById("provedorApi").textContent = item.modelo;
        tirarDestaque();
        botao.classList.add("ativa");
        painel.innerHTML = "";
        painel.classList.add("carregando");

        const tamanho = localStorage.getItem("tamanhos");
        let esqueletoMensagem = JSON.parse(tamanho) || {};
        const gaveta = esqueletoMensagem[item.id];

        if (gaveta) {
          gaveta.forEach((item) => {
            let span = document.createElement("span");
            span.className = "esqueleto " + item.tipo;
            span.style.setProperty("--altura", item.altura + "px");
            span.style.setProperty("--largura", item.largura + "px");
            painel.appendChild(span);
          });
          painel.scrollTop = painel.scrollHeight;
        }

        carregarConversa(item.id, email).finally(() => {
          if (idConversa === item.id) {
            painel.classList.remove("carregando");
            painel.querySelectorAll(".esqueleto").forEach((el) => el.remove());
          }
        });
      });

      botaoOpcoes.addEventListener("click", (evento) => {
        evento.stopPropagation();
        const menu = document.getElementById("menuConversa");
        conversaDoMenu = item.id;
        const posicao = botaoOpcoes.getBoundingClientRect();

        menu.style.top = posicao.bottom + 4 + "px";
        menu.style.left = posicao.left + "px";
        menu.hidden = false;
      });

      botao.addEventListener("contextmenu", (evento) => {
        evento.preventDefault();
        botaoOpcoes.click();
      });
      li.appendChild(botao);
      li.appendChild(botaoOpcoes);
      const nomePasta = item.provedor || "Outros";

      if (!pastas[nomePasta]) {
        const liPasta = document.createElement("li");
        liPasta.className = "pasta";
        if(nomePasta === "Caduceu"){

          liPasta.classList.add("pastaCaduceu");
        }

        const details = document.createElement("details");
        details.open = true;

        const summary = document.createElement("summary");
        summary.textContent = nomePasta;

        const ul = document.createElement("ul");

        details.appendChild(summary);
        details.appendChild(ul);
        liPasta.appendChild(details);
        historico.appendChild(liPasta);

        pastas[nomePasta] = ul; // anota no caderninho
      }

      // coloca a conversa dentro da pasta certa
      pastas[nomePasta].appendChild(li);
    }
  }
  if (resposta.status === 401) return sessaoExpirou();
}

carregarHistorico(email).finally(() => {
  historico.classList.remove("carregando");
});

async function carregarConversa(id, email) {
  const usuario = {
    email: email,
    idConversa: id,
  };
  idConversa = id;

  const jsonString = JSON.stringify(usuario, null, 2);

  const resposta = await fetch(API_URL + "/api/conversas/abrir", {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
      Authorization: "Bearer " + token,
    },
    body: jsonString,
  });
  const tamanhoMensagens = [];
  const tamanho = localStorage.getItem("tamanhos");

  if (resposta.status === 200) {
    const lista = await resposta.json();
    if (idConversa !== id) return;
    painel.innerHTML = "";
    for (const item of lista) {
      const classe = item.papel === "user" ? "mensagemUsuario" : "mensagemAPI";
      mostrarMensagem(item.conteudo, classe, item.id);

      const mensagem = {
        tipo: item.papel === "user" ? "usuario" : "resposta",
        altura: painel.lastElementChild.offsetHeight,
        largura: painel.lastElementChild.offsetWidth,
      };
      tamanhoMensagens.push(mensagem);
    }
    painel.scrollTop = painel.scrollHeight;
    let esqueletoMensagem = JSON.parse(tamanho) || {};
    esqueletoMensagem[id] = tamanhoMensagens.slice(-10);

    localStorage.setItem("tamanhos", JSON.stringify(esqueletoMensagem));
  }
  if (resposta.status === 401) return sessaoExpirou();
}

function tirarDestaque() {
  for (const botao of document.querySelectorAll("#historico .conversa")) {
    botao.classList.remove("ativa");
  }
}

novaConversa.addEventListener("click", (evento) => {
  evento.preventDefault();
  painel.classList.remove("carregando");
  if (mensagemEditando) cancelarEdicao.click();
  principal.classList.remove("modoImagem");
  modoImagem = false;
  mensagem.placeholder = "Escreva uma mensagem para o Hermes...";

  idConversa = null;
  painel.innerHTML = "";
  titulo.textContent = "";
  provedorPilula.textContent = "Sem modelo escolhido";
  tirarDestaque();
});

// ============================================================
// Parte referente ao menu da conversa (renomear e apagar)
// ============================================================
const menuConversa = document.getElementById("menuConversa");
const renomearConversa = document.getElementById("renomearConversa");
const apagarConversa = document.getElementById("apagarConversa");
let conversaDoMenu = null;
const janelaRenomear = document.getElementById("janelaRenomear");
const janelaApagar = document.getElementById("janelaApagar");
const novoTitulo = document.getElementById("novoTitulo");

async function acaoConversa(acao, email, idConversa, novoTitulo) {
  const usuario = {
    email: email,
    idConversa: idConversa,
    novoTitulo: novoTitulo,
    acao: acao,
  };
  const jsonString = JSON.stringify(usuario, null, 2);

  const resposta = await fetch(API_URL + "/api/conversas/opcoes/conversa", {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
      Authorization: "Bearer " + token,
    },
    body: jsonString,
  });
  if (resposta.status === 200) {
    carregarHistorico(email);
    return true;
  }
  if (resposta.status === 401) return sessaoExpirou();
  return false; // 400 ou 500: quem chamou decide como avisar
}

renomearConversa.addEventListener("click", (evento) => {
  evento.preventDefault();
  menuConversa.hidden = true;
  novoTitulo.value = "";
  document.getElementById("feedback").textContent = "";
  janelaRenomear.showModal();
});

apagarConversa.addEventListener("click", (evento) => {
  evento.preventDefault();
  menuConversa.hidden = true;
  janelaApagar.showModal();
});

document.getElementById("cancelarRenomear").addEventListener("click", () => {
  janelaRenomear.close();
});

document.getElementById("salvarRenomear").addEventListener("click", async () => {
  const deuCerto = await acaoConversa("renomear", email, conversaDoMenu, novoTitulo.value);
  if (!deuCerto) {
    document.getElementById("feedback").textContent = "Não foi possível renomear. Confira o nome e tente de novo.";
    return;
  }
  janelaRenomear.close();
  if (conversaDoMenu === idConversa) titulo.textContent = novoTitulo.value;
});

document.getElementById("cancelarApagar").addEventListener("click", () => {
  janelaApagar.close();
});

document.getElementById("confirmarApagar").addEventListener("click", async () => {
  janelaApagar.close();
  const deuCerto = await acaoConversa("apagar", email, conversaDoMenu, null);
  if (!deuCerto) return alert("Não foi possível apagar a conversa. Tente de novo.");
  if (conversaDoMenu === idConversa) novaConversa.click();
});

// ============================================================
// Parte referente ao perfil (nome, foto e sair)
// ============================================================
let nomeUsuario = null;

async function buscarNome(email) {
  const usuario = {
    email: email,
  };

  const resposta = await fetch(API_URL + "/api/usuario/perfil/buscar", {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
      Authorization: "Bearer " + token,
    },
  });
  if (resposta.status === 200) {
    const dados = await resposta.json();
    nomeUsuario = dados.nome;
    document.getElementById("nomeUsuario").textContent = nomeUsuario;
    document.querySelector(".perfil .avatar").textContent = nomeUsuario[0].toUpperCase();

    if (dados.fotoURL != null) {
      document.querySelector(".perfil .avatar").innerHTML = `<img src="${dados.fotoURL}" alt="Sua foto">`;
    }
  }
  if (resposta.status === 401) return sessaoExpirou();
}

buscarNome(email);

document.getElementById("sair").addEventListener("click", () => {
  localStorage.removeItem("token");
  localStorage.removeItem("email");
  window.location.href = "login.html";
});

// ============================================================
// Parte referente às mensagens (mostrar e enviar)
// ============================================================
const enviar = document.getElementById("enviar");

function mostrarMensagem(texto, classe, mensagemID) {
  // o banco guarda esse começo no texto; aqui ele sai do texto e vira a etiqueta em cima da mensagem
  const etiquetas = [];

  if (classe === "mensagemAPI" && texto.startsWith("🔎 Pesquisou na internet")) {
    texto = texto.replace("🔎 Pesquisou na internet", "").trim();
    const etiqueta = document.createElement("span");
    etiqueta.className = "etiqueta pesquisou";
    etiqueta.textContent = "Pesquisou";
    etiquetas.push(etiqueta);
  }

  if (classe === "mensagemUsuario" && texto.startsWith("🖼️ Imagem enviada")) {
    texto = texto.replace("🖼️ Imagem enviada", "").trim();
    const etiqueta = document.createElement("span");
    etiqueta.className = "etiqueta fotoAnexada";
    etiqueta.textContent = "Foto anexada";
    etiquetas.push(etiqueta);
  }

  if (classe === "mensagemAPI" && texto.startsWith("🧠 Função pensar")) {
    texto = texto.replace("🧠 Função pensar", "").trim();
    const etiqueta = document.createElement("span");
    etiqueta.className = "etiqueta pensou";
    etiqueta.textContent = "Pensou";
    etiquetas.push(etiqueta);
  }

  if (classe === "mensagemAPI" && texto.startsWith("💻 Modelo código")) {
    texto = texto.replace("💻 Modelo código", "").trim();
    const etiqueta = document.createElement("span");
    etiqueta.className = "etiqueta trocouCodigo";
    etiqueta.textContent = "Modelo código";
    etiquetas.push(etiqueta);
  }

  if (classe === "mensagemAPI" && texto.startsWith("📝 Modelo texto")) {
    texto = texto.replace("📝 Modelo texto", "").trim();
    const etiqueta = document.createElement("span");
    etiqueta.className = "etiqueta trocouTexto";
    etiqueta.textContent = "Modelo texto";
    etiquetas.push(etiqueta);
  }

  const Mensagem = document.createElement("p");
  Mensagem.innerHTML = DOMPurify.sanitize(marked.parse(texto));
  for (const bloco of Mensagem.querySelectorAll("pre code")) {
    hljs.highlightElement(bloco);
  }
  Mensagem.className = classe;
  Mensagem.prepend(...etiquetas);
  painel.appendChild(Mensagem);
  painel.scrollTop = painel.scrollHeight;

  if (classe === "mensagemUsuario") {
    const opcoes = document.createElement("button");
    opcoes.textContent = "...";
    opcoes.className = "botaoOpcoes";

    Mensagem.appendChild(opcoes);

    opcoes.addEventListener("click", (evento) => {
      evento.stopPropagation();
      const menu = document.getElementById("menuMensagem");
      mensagemDoMenu = mensagemID;
      textoDoMenu = texto;
      const posicao = opcoes.getBoundingClientRect();

      menu.style.top = posicao.bottom + 4 + "px";
      menu.style.left = posicao.left + "px";
      menu.hidden = false;
    });
  }
  const copiar = document.createElement("button");
  copiar.textContent = "copiar";
  copiar.className = "botaoCopiar";

  Mensagem.appendChild(copiar);

  copiar.addEventListener("click", (evento) => {
    const ultimoCopiado = document.querySelector(".copiado");
    if (ultimoCopiado) {
      ultimoCopiado.classList.remove("copiado");
      ultimoCopiado.textContent = "copiar";
    }

    navigator.clipboard.writeText(texto);
    copiar.textContent = "copiado";
    copiar.classList.add("copiado");
  });
}

function mostrarAviso(texto) {
  document.querySelector(".avisoFlutuante")?.remove();

  const aviso = document.createElement("p");
  aviso.className = "avisoFlutuante";
  aviso.textContent = texto;
  document.querySelector(".ChatBot").appendChild(aviso);

  setTimeout(() => aviso.remove(), 3000);
}

function separarPalavras(caixa) {
  for (let no of [...caixa.childNodes]) {
    if (no.nodeType === Node.TEXT_NODE) {
      const novo = document.createDocumentFragment();

      for (const pedaco of no.textContent.split(/(\s+)/)) {
        if (pedaco.trim() === "") {
          novo.append(pedaco);
        } else {
          const span = document.createElement("span");
          span.classList.add("palavra");
          span.textContent = pedaco;
          novo.append(span);
        }
      }
      no.replaceWith(novo);
    } else if (no.nodeName === "PRE") {
      no.firstElementChild.classList.add("palavra");
    } else {
      separarPalavras(no);
    }
  }
}
async function enviarJSON(textoMensagem, email, modelo, imagem, signal, modoCaduceu) {
  const conversaDeOrigem = idConversa;

  const usuario = {
    mensagem: textoMensagem,
    email: email,
    idConversa: idConversa,
    modelo: modelo,
    provedor: listaModelos.selectedOptions[0].dataset.provedor,
    imagem: imagem,
    modoCaduceu: modoCaduceu,
  };

  const jsonString = JSON.stringify(usuario, null, 2);

  let resposta;
  try {
    resposta = await fetch(API_URL + "/api/auth/chat-bot", {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
        Authorization: "Bearer " + token,
      },
      body: jsonString,
      signal,
    });
  } catch (erro) {
    if (erro.name === "AbortError") {
      throw erro;
    }
    if (idConversa === conversaDeOrigem) {
      mostrarMensagem(
        "Não consegui falar com o servidor. Ele pode estar acordando: espere um minuto e envie de novo.",
        "mensagemAPI",
      );
      mensagem.value = textoMensagem;
    }
    return;
  } finally {
  }

  if (resposta.status === 200) {
    await carregarHistorico(email);

    const leitor = resposta.body.getReader();
    const decodificador = new TextDecoder();
    let mensagem = "";

    const mensagemAPI = document.createElement("p");
    mensagemAPI.className = "mensagemAPI";
    if (idConversa === conversaDeOrigem) painel.appendChild(mensagemAPI);

    let horas = [];
    function desenhar() {
      if (idConversa === conversaDeOrigem) {
        mensagemAPI.innerHTML = DOMPurify.sanitize(marked.parse(mensagem));
        for (const bloco of mensagemAPI.querySelectorAll("pre code")) {
          hljs.highlightElement(bloco);
        }
        separarPalavras(mensagemAPI);
        const agora = performance.now();
        const palavras = mensagemAPI.querySelectorAll(".palavra");

        let ritmo = Math.min(30, 3000 / palavras.length);

        for (let i = horas.length; i < palavras.length; i++) {
          const anterior = horas[i - 1] || 0;
          horas[i] = Math.max(agora, anterior + ritmo);
        }
        for (let i = 0; i < palavras.length; i++) {
          palavras[i].style.animationDelay = horas[i] - agora + "ms";
        }
      }
    }

    let relogio = setInterval(() => {
      desenhar();
    }, 50);
    try {
      while (true) {
        const parte = await leitor.read();
        if (parte.done) break;
        const texto = decodificador.decode(parte.value, { stream: true });
        mensagem += texto;
      }
    } finally {
      clearInterval(relogio);
    }

    desenhar();

    const ultima = horas[horas.length - 1] || 0;
    const falta = ultima + 240 - performance.now();
    await new Promise((pronto) => setTimeout(pronto, falta));

    if (idConversa === conversaDeOrigem) await carregarConversa(idConversa, email);
    carregarHistorico(email);
  } else if (resposta.status === 400) {
    mostrarMensagem(await resposta.json(), "mensagemAPI");
    mensagem.value = textoMensagem;
  } else if (resposta.status === 401) return sessaoExpirou();
  else if (resposta.status === 500) {
    const erro = await resposta.json();
    mostrarMensagem(erro.detail, "mensagemAPI");
    mensagem.value = textoMensagem;
  }
}

mensagem.addEventListener("keydown", (evento) => {
  if (evento.key === "Enter" && enviar.classList.contains("cancelar")) {
    return;
  } else if (evento.key === "Enter" && !evento.shiftKey && !enviar.classList.contains("cancelar")) {
    evento.preventDefault();
    enviar.click();
  }
});

let controler = null;
enviar.addEventListener("click", async (evento) => {
  evento.preventDefault();

  try {
    if (evento.key === "Enter" && enviar.classList.contains("cancelar")) return;

    if (enviar.classList.contains("cancelar")) {
      controler?.abort();
      return;
    }

    controler = new AbortController();
    const signal = controler.signal;

    enviar.classList.add("cancelar");

    if (mensagemEditando === true) {
      if (!mensagem.value.trim()) {
        return;
      }
      const deuCerto = await acaoMensagem(email, mensagemDoMenu);
      if (!deuCerto) {
        return;
      }
      barraEditando.hidden = true;
      mensagemEditando = null;
    }

    if (modoImagem === true) {
      const texto = mensagem.value.trim();
      if (!texto) return;
      mensagem.value = "";
      mostrarMensagem(texto, "mensagemUsuario");
      enviar.disabled = true;
      const deuCerto = await criarImagem(texto);

      if (!deuCerto && modoImagem) {
        mostrarMensagem(
          listaProvedores.includes("Cloudflare") || listaProvedores.includes("Pollinations")
            ? "Não deu pra criar a imagem agora. Espere um pouco e tente de novo, ou mude a descrição."
            : "Pra gerar imagens, cadastre uma chave grátis do Cloudflare na aba Chaves das [Configurações](configuracoes.html).",
          "mensagemAPI",
        );
        mensagem.value = texto;
      }
      enviar.disabled = false;
      return;
    }

    const texto = mensagem.value.trim();
    if (!texto) return;
    mensagem.value = "";
    mostrarMensagem(fotoEscolhida ? "🖼️ Imagem enviada\n\n" + texto : texto, "mensagemUsuario");

    if (!listaModelos.value) {
      mostrarMensagem(
        "Pra conversar, cadastre pelo menos uma chave de API nas [Configurações](configuracoes.html).",
        "mensagemAPI",
      );
      return;
    }

    if (idConversa === null) {
      await criarChat(idConversa, listaModelos.value, modoAtivado);
    }

    let foto = fotoEscolhida;
    fotoEscolhida = null;
    escolherFoto.value = "";
    anexarImagem.classList.remove("anexado");
    await enviarJSON(texto, email, listaModelos.value, foto, signal, modoAtivado);

    mensagemEditando = null;
  } catch (erro) {
    if (erro.name === "AbortError") {
      mostrarAviso("Resposta cancelada.");
      return;
    }
    mostrarMensagem("Não consegui falar com o servidor. Tente de novo.", "mensagemAPI");
  } finally {
    enviar.classList.remove("cancelar");
    controler = null;
  }
});

// ============================================================
// Parte referente ao menu da mensagem (apagar e editar)
// ============================================================
const menuMensagem = document.getElementById("menuMensagem");
const apagarMensagem = document.getElementById("apagarMensagem");
const editarMensagem = document.getElementById("editarMensagem");
const cancelarEdicao = document.getElementById("cancelarEdicao");
const cancelarApagarMensagem = document.getElementById("cancelarApagarMensagem");
const confirmarApagarMensagem = document.getElementById("confirmarApagarMensagem");
let mensagemDoMenu = null;
let textoDoMenu = null;
let mensagemEditando = null;
const janelaApagarMensagem = document.getElementById("janelaApagarMensagem");
const barraEditando = document.getElementById("barraEditando");

async function acaoMensagem(email, idMensagem, mensagemEditada) {
  const usuario = {
    email: email,
    idMensagem: idMensagem,
    mensagemEditada: mensagemEditada,
  };
  const jsonString = JSON.stringify(usuario, null, 2);

  const resposta = await fetch(API_URL + "/api/conversas/opcoes/mensagem", {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
      Authorization: "Bearer " + token,
    },
    body: jsonString,
  });
  if (resposta.status === 200) {
    await carregarConversa(idConversa, email);
    return true;
  }
  if (resposta.status === 401) return sessaoExpirou();
  return false; // 400 ou 500: quem chamou decide como avisar
}

apagarMensagem.addEventListener("click", (evento) => {
  menuMensagem.hidden = true;
  janelaApagarMensagem.showModal();
});

confirmarApagarMensagem.addEventListener("click", async (evento) => {
  const deuCerto = await acaoMensagem(email, mensagemDoMenu);
  if (!deuCerto) {
    document.getElementById("feedbackApagarMensagem").textContent = "Não foi possível apagar. Tente de novo.";
    return;
  }
  carregarConversa(idConversa, email);
  janelaApagarMensagem.close();
});

cancelarApagarMensagem.addEventListener("click", (evento) => {
  janelaApagarMensagem.close();
});

editarMensagem.addEventListener("click", (evento) => {
  barraEditando.hidden = false;
  mensagem.value = textoDoMenu;
  mensagemEditando = true;
  menuMensagem.hidden = true;
});

cancelarEdicao.addEventListener("click", (evento) => {
  barraEditando.hidden = true;
  mensagem.value = "";
  mensagemEditando = null;
});

// fecha o menu da conversa e o da mensagem quando clica fora ou aperta Esc
document.addEventListener("click", (evento) => {
  if (!menuConversa.hidden && !menuConversa.contains(evento.target)) {
    menuConversa.hidden = true;
  }
  if (!menuMensagem.hidden && !menuMensagem.contains(evento.target)) {
    menuMensagem.hidden = true;
  }
});

document.addEventListener("keydown", (evento) => {
  if (evento.key === "Escape") {
    menuConversa.hidden = true;
    menuMensagem.hidden = true;
  }
});

// ============================================================
// Parte referente à escolha do modelo
// ============================================================
const listaModelos = document.getElementById("selecionarModelo");
const provedorPilula = document.getElementById("provedorApi");
const listaProvedores = [];

async function verModelos() {
  const resposta = await fetch(API_URL + "/api/modelos", {
    method: "GET",
    headers: { Authorization: "Bearer " + token },
  });
  if (resposta.status === 200) {
    const dados = await resposta.json();
    listaModelos.innerHTML = "";
    if (favoritos.length === 0) {
      mostrarFavoritos = false;
      filtrarFavoritos.classList.remove("ativo");
    }

    const grupoFavoritos = document.createElement("optgroup");
    grupoFavoritos.label = "Favoritos";
    listaModelos.appendChild(grupoFavoritos);

    for (const provedor of dados.provedores) {
      listaProvedores.push(provedor.nome);
      if (provedor.modelos.length === 0) continue;
      const grupo = document.createElement("optgroup");
      grupo.label = provedor.nome;

      for (const modelo of provedor.modelos) {
        const opcao = document.createElement("option");
        opcao.value = modelo;
        opcao.textContent = modelo;
        opcao.dataset.provedor = provedor.nome;
        grupo.appendChild(opcao);

        if (favoritos.includes(provedor.nome + " | " + modelo)) {
          const opcaoFavorita = document.createElement("option");
          opcaoFavorita.value = modelo;
          opcaoFavorita.textContent = modelo + " | " + provedor.nome;
          opcaoFavorita.dataset.provedor = provedor.nome;
          grupoFavoritos.appendChild(opcaoFavorita);
        }
      }
      if (!mostrarFavoritos) {
        listaModelos.appendChild(grupo);
      }
    }
    if (grupoFavoritos.children.length === 0) {
      grupoFavoritos.remove();

      // nenhum favorito apareceu na lista: com o filtro ligado o seletor ficaria vazio,
      // então desliga o filtro e monta de novo com todos os modelos
      if (mostrarFavoritos) {
        mostrarFavoritos = false;
        filtrarFavoritos.classList.remove("ativo");
        return verModelos();
      }
    }
    // o filtro só aparece se algum favorito apareceu de verdade na lista
    filtrarFavoritos.hidden = grupoFavoritos.children.length === 0;
    atualizarEstrela();
  }
  if (resposta.status === 401) return sessaoExpirou();
}

verModelos();

// ============================================================
// Parte referente aos favoritos
// ============================================================
const filtrarFavoritos = document.getElementById("filtrarFavoritos");
const favoritarModelo = document.getElementById("favoritarModelo");
let favoritos = [];
let mostrarFavoritos = false;

function verModelosFav() {
  const textoFavoritos = localStorage.getItem("favoritos");

  if (textoFavoritos !== null) {
    favoritos = JSON.parse(textoFavoritos);
    atualizarEstrela();
  }
}

function atualizarEstrela() {
  const opcao = listaModelos.selectedOptions[0];
  if (!opcao) return;
  const favorito = opcao.dataset.provedor + " | " + opcao.value;

  if (favoritos.includes(favorito)) {
    favoritarModelo.classList.add("favorito");
  } else {
    favoritarModelo.classList.remove("favorito");
  }
}

verModelosFav();

favoritarModelo.addEventListener("click", async (evento) => {
  const modelo = listaModelos.value;
  const provedor = listaModelos.selectedOptions[0].dataset.provedor;
  const favorito = provedor + " | " + modelo;

  if (favoritos.includes(favorito)) {
    favoritos = favoritos.filter((m) => m !== favorito);
  } else {
    favoritos.push(favorito);
  }
  localStorage.setItem("favoritos", JSON.stringify(favoritos));

  await verModelos();
  listaModelos.value = modelo;
  atualizarEstrela();
});

filtrarFavoritos.addEventListener("click", (evento) => {
  mostrarFavoritos = !mostrarFavoritos;

  if (mostrarFavoritos) {
    filtrarFavoritos.classList.add("ativo");
  } else {
    filtrarFavoritos.classList.remove("ativo");
  }

  verModelos();
});

listaModelos.addEventListener("change", atualizarEstrela);

// ============================================================
// Parte referente ao áudio
// ============================================================
const barraEnviar = document.querySelector(".enviarMensagem");
const gravador = document.getElementById("gravador");
let audioStream;
let mediaRecorder;
let audioChunks = [];
let audioBlob;
let audioGravando = false;

async function transcreverAudio(audio) {
  const dados = new FormData();
  dados.append("audio", audio, "audio.webm");

  const resposta = await fetch(API_URL + "/api/audio", {
    method: "POST",
    headers: {
      Authorization: "Bearer " + token,
    },
    body: dados,
  });
  if (resposta.status === 200) {
    const dados = await resposta.json();
    if (mensagem.value !== "") mensagem.value += " ";
    mensagem.value += dados.audioTranscrito;
  }
  if (resposta.status === 401) return sessaoExpirou();
}

async function comecarGravar() {
  try {
    audioStream = await navigator.mediaDevices.getUserMedia({ audio: true });

    mediaRecorder = new MediaRecorder(audioStream);
    audioChunks = [];

    mediaRecorder.ondataavailable = (e) => {
      if (e.data.size > 0) audioChunks.push(e.data);
    };

    mediaRecorder.onstop = () => {
      for (const faixa of audioStream.getTracks()) {
        faixa.stop();
      }
      audioBlob = new Blob(audioChunks, { type: "audio/webm" });
      barraEnviar.classList.add("transcrevendo");
      transcreverAudio(audioBlob, email).finally(() => {
        barraEnviar.classList.remove("transcrevendo");
      });
    };

    mediaRecorder.start();

    audioGravando = true;
  } catch (err) {
    if (err.name === "NotAllowedError") {
      alert("Você bloqueou o acesso ao microfone. Para transcrever áudio, permita a gravação.");
    } else if (err.name === "NotFoundError") {
      alert("Nenhum microfone encontrado. Conecte um dispositivo.");
    } else {
      alert("Erro ao acessar o microfone: " + err.message);
    }
  }
}

gravador.addEventListener("click", async (evento) => {
  if (!listaProvedores.includes("Groq")) {
    mostrarMensagem(
      "Pra transcrever áudio, você precisa de uma chave grátis do Groq. Pega em [console.groq.com/keys](https://console.groq.com/keys) e cola na aba Chaves das [Configurações](configuracoes.html).",
      "mensagemAPI",
    );
    return;
  }
  if (audioGravando) {
    if (mediaRecorder && mediaRecorder.state !== "inactive") {
      barraEnviar.classList.remove("gravando");
      mediaRecorder.stop();
    }
    audioGravando = false;
    gravador.textContent = "🎙️";
  } else if (!audioGravando) {
    // o microfone abre uma vez só; a barra só muda se ele abriu de verdade
    gravador.disabled = true;
    await comecarGravar();
    gravador.disabled = false;

    if (audioGravando) {
      gravador.textContent = "🛑";
      barraEnviar.classList.add("gravando");
    }
  }
});

// ============================================================
// Parte referente ao gerador de imagem
// ============================================================
const geradorImagem = document.getElementById("geradorImagem");
let modoImagem = false;

async function criarImagem(prompt) {
  const usuario = {
    prompt: prompt,
  };
  const jsonString = JSON.stringify(usuario, null, 2);

  let resposta;
  try {
    resposta = await fetch(API_URL + "/api/imagem", {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
        Authorization: "Bearer " + token,
      },
      body: jsonString,
    });
  } catch (erro) {
    return false; // sem internet ou servidor acordando
  }
  if (resposta.status === 200) {
    const dados = await resposta.json();
    const caixaImagem = document.createElement("div");
    caixaImagem.className = "mensagemAPI imagemGerada";

    const imagem = document.createElement("img");
    imagem.onload = () => (painel.scrollTop = painel.scrollHeight);
    imagem.src = dados.imagem;

    const baixar = document.createElement("a");
    baixar.className = "baixarImagem";
    baixar.href = dados.imagem;
    baixar.download = "hermes-imagem.png";
    baixar.textContent = "Baixar";

    caixaImagem.appendChild(imagem);
    caixaImagem.appendChild(baixar);
    painel.appendChild(caixaImagem);
    painel.scrollTop = painel.scrollHeight;

    return true;
  }
  if (resposta.status === 401) return sessaoExpirou();
  if (mensagemEditando) cancelarEdicao.click();
  return false;
}

geradorImagem.addEventListener("click", (evento) => {
  evento.preventDefault();
  painel.classList.remove("carregando");
  if (mensagemEditando) cancelarEdicao.click();

  idConversa = null;
  painel.innerHTML = "";
  titulo.textContent = "Gerador de imagem";
  principal.classList.add("modoImagem");
  mensagem.placeholder = "Descreva a imagem que você quer criar...";
  tirarDestaque();

  const temProvedor = listaProvedores.includes("Cloudflare") || listaProvedores.includes("Pollinations");

  if (!temProvedor) {
    mostrarMensagem(
      "Pra gerar imagens, você precisa de uma chave grátis do Cloudflare. O passo a passo está na aba Chaves aceitas das [Configurações](configuracoes.html).",
      "mensagemAPI",
    );
  }

  modoImagem = true;
});

// ============================================================
// Parte referente ao leitor de imagem (anexar foto)
// ============================================================
let fotoEscolhida = null;
let escolherFoto = document.getElementById("arquivoImagem");
const anexarImagem = document.getElementById("anexarImagem");

function prepararFoto(arquivo) {
  return new Promise((resolve, reject) => {
    const imagem = new Image();

    imagem.onload = () => {
      const canvas = document.createElement("canvas"); // primeiro cria o canvas

      const escala = Math.min(1, 1024 / Math.max(imagem.width, imagem.height));
      canvas.width = imagem.width * escala;
      canvas.height = imagem.height * escala;
      canvas.getContext("2d").drawImage(imagem, 0, 0, canvas.width, canvas.height);

      URL.revokeObjectURL(imagem.src);
      const foto = canvas.toDataURL("image/jpeg", 0.85);
      resolve(foto);
    };
    imagem.onerror = () => reject(new Error("Não deu pra abrir essa imagem."));
    imagem.src = URL.createObjectURL(arquivo);
  });
}

anexarImagem.addEventListener("click", () => {
  const provedores = ["Gemini", "Groq", "Pollinations"];
  const temProvedor = provedores.some((p) => listaProvedores.includes(p));

  if (!temProvedor) {
    mostrarMensagem(
      "Pra ler imagens, cadastre uma chave do Gemini, Groq ou Pollinations na aba Chaves das [Configurações](configuracoes.html).",
      "mensagemAPI",
    );
    return;
  }
  escolherFoto.click();
});

escolherFoto.addEventListener("change", async (evento) => {
  const arquivo = escolherFoto.files[0];
  fotoEscolhida = await prepararFoto(arquivo);
  anexarImagem.classList.add("anexado");
});

// ============================================================
// Parte referente ao modo caduceu (o modelo que responde é trocado de acordo com a necessidade)
// ============================================================

const modoCadeceu = document.getElementById("botaoCaduceu");
const conversasNormais = document.getElementById("conversasNormais");
let modoAtivado = false;

modoCadeceu.addEventListener("click", (evento) => {
  principal.classList.add("modoCaduceu");

  modoAtivado = true;;
  novaConversa.click()
});

conversasNormais.addEventListener("click", (evento) => {
  principal.classList.remove("modoCaduceu");

  modoAtivado = false;
  novaConversa.click()
});


