const enviar = document.getElementById("enviar");
const barraLateral = document.getElementById("ocultarBarraLateral");
const novaConversa = document.getElementById("novaConversa");
const mensagem = document.getElementById("mensagem");
const painel = document.getElementById("mensagens");
const busca = document.getElementById("buscarConversas");
const principal = document.querySelector(".Principal");
const titulo = document.getElementById("tituloConversa");
const listaModelos = document.getElementById("selecionarModelo");
const provedorPilula = document.getElementById("provedorApi");
const menuConversa = document.getElementById("menuConversa");
const menuMensagem = document.getElementById("menuMensagem");
const renomearConversa = document.getElementById("renomearConversa");
const apagarConversa = document.getElementById("apagarConversa");
const apagarMensagem = document.getElementById("apagarMensagem");
const editarMensagem = document.getElementById("editarMensagem");
const cancelarEdicao = document.getElementById("cancelarEdicao");
const cancelarApagarMensagem = document.getElementById("cancelarApagarMensagem");
const confirmarApagarMensagem = document.getElementById("confirmarApagarMensagem");
const email = sessionStorage.getItem("email");
const token = sessionStorage.getItem("token");
let idConversa = null;
let nomeUsuario = null;
let conversaDoMenu = null;
let mensagemDoMenu = null;
let textoDoMenu = null;
let mensagemEditando = null;
let permissaoMicrofone = null;
const listaProvedores = [];

function sessaoExpirou() {
  sessionStorage.clear();
  window.location.href = "login.html";
}

function mostrarMensagem(texto, classe, mensagemID) {
  const Mensagem = document.createElement("p");
  Mensagem.innerHTML = DOMPurify.sanitize(marked.parse(texto));
  for (const bloco of Mensagem.querySelectorAll("pre code")) {
    hljs.highlightElement(bloco);
  }
  Mensagem.className = classe;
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
    const historico = document.getElementById("historico");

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

      if (item.id === idConversa) {
        titulo.textContent = item.titulo;
        botao.classList.add("ativa");
      }

      botao.addEventListener("click", () => {
        principal.classList.remove("modoImagem");
        modoImagem = false;
        mensagem.placeholder = "Escreva uma mensagem para o Hermes...";
        titulo.textContent = item.titulo;
        document.getElementById("provedorApi").textContent = item.modelo;
        tirarDestaque();
        botao.classList.add("ativa");
        carregarConversa(item.id, email);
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

carregarHistorico(email);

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
  if (resposta.status === 200) {
    const lista = await resposta.json();
    painel.innerHTML = "";
    for (const item of lista) {
      const classe = item.papel === "user" ? "mensagemUsuario" : "mensagemAPI";
      mostrarMensagem(item.conteudo, classe, item.id);
    }
  }
  if (resposta.status === 401) return sessaoExpirou();
}

async function enviarJSON(textoMensagem, email, modelo, imagem) {
  if (enviar.disabled) return;
  enviar.disabled = true;
  const conversaDeOrigem = idConversa;

  const usuario = {
    mensagem: textoMensagem,
    email: email,
    idConversa: idConversa,
    modelo: modelo,
    provedor: listaModelos.selectedOptions[0].dataset.provedor,
    imagem: imagem,
  };

  const jsonString = JSON.stringify(usuario, null, 2);

  const resposta = await fetch(API_URL + "/api/auth/chat-bot", {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
      Authorization: "Bearer " + token,
    },
    body: jsonString,
  });
  enviar.disabled = false;

  if (resposta.status === 200) {
    const novoId = Number(resposta.headers.get("X-Conversa-Id"));
    await carregarHistorico(email);

    const leitor = resposta.body.getReader();
    const decodificador = new TextDecoder();
    let mensagem = "";

    const mensagemAPI = document.createElement("p");
    mensagemAPI.className = "mensagemAPI";
    if (idConversa === conversaDeOrigem) painel.appendChild(mensagemAPI);

    while (true) {
      const parte = await leitor.read();
      if (parte.done) break;
      const texto = decodificador.decode(parte.value, { stream: true });
      mensagem += texto;

      if (idConversa === conversaDeOrigem) {
        mensagemAPI.innerHTML = DOMPurify.sanitize(marked.parse(mensagem));
        for (const bloco of mensagemAPI.querySelectorAll("pre code")) {
          hljs.highlightElement(bloco);
        }

        painel.scrollTop = painel.scrollHeight;
      }
    }
    document.getElementById("provedorApi").textContent = modelo;

    if (idConversa === conversaDeOrigem) {
      idConversa = novoId;
      await carregarConversa(idConversa, email);
    }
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
      const grupo = document.createElement("optgroup");
      grupo.label = provedor.nome;
      listaProvedores.push(provedor.nome);

      for (const modelo of provedor.modelos) {
        const opcao = document.createElement("option");
        opcao.value = modelo;
        opcao.textContent = modelo;
        opcao.dataset.provedor = provedor.nome;
        grupo.appendChild(opcao);

        if (favoritos.includes(modelo)) {
          const opcaoFavorita = document.createElement("option");
          opcaoFavorita.value = modelo;
          opcaoFavorita.textContent = modelo;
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

mensagem.addEventListener("keydown", (evento) => {
  if (evento.key === "Enter" && !evento.shiftKey) {
    evento.preventDefault();
    enviar.click();
  }
});

enviar.addEventListener("click", async (evento) => {
  evento.preventDefault();
  if (mensagemEditando === true) {
    const deuCerto = await acaoMensagem(email, mensagemDoMenu);
    if (!deuCerto) {
      return;
    }
    await carregarConversa(idConversa, email);
  }

  if (modoImagem === true) {
    const texto = mensagem.value.trim();
    if (!texto) return;
    mensagem.value = "";
    mostrarMensagem(texto, "mensagemUsuario");
    await criarImagem(texto);
    return;
  }

  const texto = mensagem.value.trim();
  if (!texto) return;
  mensagem.value = "";
  mostrarMensagem(texto, "mensagemUsuario");
  enviarJSON(texto, email, listaModelos.value, fotoEscolhida);

  fotoEscolhida = null;
  escolherFoto.value = ""; // deixa escolher a mesma imagem de novo
  anexarImagem.classList.remove("anexado");

  mensagemEditando = null;
});

novaConversa.addEventListener("click", (evento) => {
  evento.preventDefault();
  principal.classList.remove("modoImagem");
  modoImagem = false;
  mensagem.placeholder = "Escreva uma mensagem para o Hermes...";

  idConversa = null;
  painel.innerHTML = "";
  titulo.textContent = "";
  provedorPilula.textContent = "Sem modelo escolhido";
  tirarDestaque();
});

const janelaRenomear = document.getElementById("janelaRenomear");
const janelaApagar = document.getElementById("janelaApagar");
const novoTitulo = document.getElementById("novoTitulo");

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

function tirarDestaque() {
  for (const botao of document.querySelectorAll("#historico .conversa")) {
    botao.classList.remove("ativa");
  }
}

document.getElementById("sair").addEventListener("click", () => {
  sessionStorage.clear();
  window.location.href = "login.html";
});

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

const janelaApagarMensagem = document.getElementById("janelaApagarMensagem");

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

const barraEditando = document.getElementById("barraEditando");

editarMensagem.addEventListener("click", (evento) => {
  barraEditando.hidden = false;
  mensagem.value = textoDoMenu;
  mensagemEditando = true;
});

cancelarEdicao.addEventListener("click", (evento) => {
  barraEditando.hidden = true;
  mensagem.value = "";
  mensagemEditando = null;
});

// Parte referente ao audio

const barraEnviar = document.querySelector(".enviarMensagem");
const gravador = document.getElementById("gravador");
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
    mensagem.value = dados.audioTranscrito;
  }
  if (resposta.status === 401) return sessaoExpirou();
}

async function pedirPermissao() {
  try {
    audioStream = await navigator.mediaDevices.getUserMedia({ audio: true });

    permissaoMicrofone = true;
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
      transcreverAudio(audioBlob, email);
    };

    mediaRecorder.start();

    audioGravando = true;
  } catch (err) {
    console.error("Não foi possível acessar o microfone:", err);
    alert("Permissão negada ou microfone não encontrado.");
  }
}

gravador.addEventListener("click", async (evento) => {
  if (!listaProvedores.includes("Groq")) {
    alert("Para transcrever áudio, você precisa inserir a sua chave de API do provedor Groq.");
    return;
  }
  pedirPermissao();
  if (audioGravando) {
    if (mediaRecorder && mediaRecorder.state !== "inactive") {
      barraEnviar.classList.remove("gravando");
      mediaRecorder.stop();
    }
    audioGravando = false;
    gravador.textContent = "🎙️";
  } else if (!audioGravando) {
    gravador.textContent = "🛑";
    barraEnviar.classList.add("gravando");
    comecarGravar();
  }
});

// Parte referente ao gerador de imagem

const geradorImagem = document.getElementById("geradorImagem");
let modoImagem = false;

async function criarImagem(prompt) {
  const usuario = {
    prompt: prompt,
  };
  const jsonString = JSON.stringify(usuario, null, 2);

  const resposta = await fetch(API_URL + "/api/imagem", {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
      Authorization: "Bearer " + token,
    },
    body: jsonString,
  });
  if (resposta.status === 200) {
    const dados = await resposta.json();
    const caixaImagem = document.createElement("div");
    caixaImagem.className = "mensagemAPI imagemGerada";

    const imagem = document.createElement("img");
    imagem.src = dados.imagem;

    const baixar = document.createElement("a");
    baixar.className = "baixarImagem";
    baixar.href = dados.imagem;
    baixar.download = "hermes-imagem.png";
    baixar.textContent = "Baixar";

    caixaImagem.appendChild(imagem);
    caixaImagem.appendChild(baixar);
    painel.appendChild(caixaImagem);
    return true;
  }
  if (resposta.status === 401) return sessaoExpirou();
  return false; // 400 ou 500: quem chamou decide como avisar
}

geradorImagem.addEventListener("click", (evento) => {
  evento.preventDefault();
  idConversa = null;
  painel.innerHTML = "";
  titulo.textContent = "Gerador de imagem";
  principal.classList.add("modoImagem");
  mensagem.placeholder = "Descreva a imagem que você quer criar...";
  tirarDestaque();

  modoImagem = true;
});

//Favoritar os modelos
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
verModelosFav();

favoritarModelo.addEventListener("click", async (evento) => {
  const modelo = listaModelos.value;
  if (favoritos.includes(modelo)) {
    favoritos = favoritos.filter((m) => m !== modelo);
  } else {
    favoritos.push(modelo);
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

function atualizarEstrela() {
  if (favoritos.includes(listaModelos.value)) {
    favoritarModelo.classList.add("favorito");
  } else {
    favoritarModelo.classList.remove("favorito");
  }
}

listaModelos.addEventListener("change", atualizarEstrela);

//enviar fotos

let fotoEscolhida = null;
let escolherFoto = document.getElementById("arquivoImagem");
const anexarImagem = document.getElementById("anexarImagem");
anexarImagem.addEventListener("click", () => {
  escolherFoto.click();
});

escolherFoto.addEventListener("change", async (evento) => {
  const arquivo = escolherFoto.files[0];
  fotoEscolhida = await prepararFoto(arquivo);
  anexarImagem.classList.add("anexado");
});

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
