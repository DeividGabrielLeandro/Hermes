const memoria = document.getElementById("memoria");
const perfil = document.getElementById("perfil");
const chaves = document.getElementById("chaves");
const chavesAceitas = document.getElementById("chavesAceitas");
const email = localStorage.getItem("email");
const token = localStorage.getItem("token");
let escolherFoto = document.getElementById("escolherFoto");
let salvarPerfil = document.getElementById("salvarPerfil");
let geral = document.getElementById("geral");
let pasta = document.getElementById("pasta");
let conversa = document.getElementById("conversa");
let palavrasGeral = document.getElementById("palavrasGeral");
let palavrasPasta = document.getElementById("palavrasPasta");
let palavrasConversa = document.getElementById("palavrasConversa");
let mensagensEnviadas = document.getElementById("mensagensEnviadas");
let salvarMemoria = document.getElementById("salvarMemoria");
const salvarChave = document.getElementById("salvarChave");
const campoChave = document.getElementById("novaChave");
const listaChaves = document.getElementById("listaChaves");
const mensagemApi = document.getElementById("mensagemApiSalva");
const cancelarChave = document.getElementById("cancelarChave");
const selecionarProvedor = document.getElementById("selecionarProvedor");
const novaChave = document.getElementById("novaChave");
const mascote = document.getElementById("mascote");
const mostrarMascote = document.getElementById("mostrarMascote");

let nomeUsuario;
let fotoEscolhida = null;

function sessaoExpirou() {
  localStorage.removeItem("token");
  localStorage.removeItem("email");
  window.location.href = "login.html";
}

function prepararFoto(arquivo) {
  return new Promise((resolve, reject) => {
    const imagem = new Image();

    imagem.onload = () => {
      const tamanho = 256;
      const lado = Math.min(imagem.width, imagem.height);
      const x = (imagem.width - lado) / 2;
      const y = (imagem.height - lado) / 2;

      const canvas = document.createElement("canvas");
      canvas.width = tamanho;
      canvas.height = tamanho;
      canvas.getContext("2d").drawImage(imagem, x, y, lado, lado, 0, 0, tamanho, tamanho);

      URL.revokeObjectURL(imagem.src);
      const foto = canvas.toDataURL("image/jpeg", 0.85);
      document.querySelector(".perfilPrincipal .avatar").innerHTML = `<img src="${foto}" alt="Sua foto">`;
      resolve(foto);
    };

    imagem.onerror = () => reject(new Error("Não deu pra abrir essa imagem."));
    imagem.src = URL.createObjectURL(arquivo);
  });
}

async function buscarPerfil(email) {
  const usuario = {
    email: email,
  };
  const jsonString = JSON.stringify(usuario, null, 2);

  const resposta = await fetch(API_URL + "/api/usuario/perfil/buscar", {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
      Authorization: "Bearer " + token,
    },
    body: jsonString,
  });
  if (resposta.status === 200) {
    const dados = await resposta.json();
    nomeUsuario = dados.nome;
    document.getElementById("nomeUsuario").value = nomeUsuario;
    4;

    if (dados.fotoURL != null) {
      fotoEscolhida = dados.fotoURL;
      document.querySelector(".perfilPrincipal .avatar").innerHTML = `<img src="${dados.fotoURL}" alt="Sua foto">`;
    }
  }
  if (resposta.status === 401) return sessaoExpirou();
}
buscarPerfil(email);

async function atualizarPerfil(email, fotoURL, nome) {
  const usuario = {
    email: email,
    fotoURL: fotoURL,
    nome: nome,
  };

  const jsonString = JSON.stringify(usuario, null, 2);

  const resposta = await fetch(API_URL + "/api/usuario/perfil/salvar", {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
      Authorization: "Bearer " + token,
    },
    body: jsonString,
  });
  if (resposta.status === 200) {
    buscarPerfil(email);
  }
  if (resposta.status === 401) return sessaoExpirou();
}

async function configuracaoSalvar(
  email,
  contextoGeral,
  contextoPasta,
  contextoConversa,
  limitePalavrasConversa,
  limitePalavrasPasta,
  limitePalavrasGeral,
  mensagensRecentes,
) {
  const usuario = {
    email: email,
    contextoGeral: contextoGeral,
    contextoPasta: contextoPasta,
    contextoConversa: contextoConversa,
    limitePalavrasConversa: limitePalavrasConversa,
    limitePalavrasPasta: limitePalavrasPasta,
    limitePalavrasGeral: limitePalavrasGeral,
    mensagensRecentes: mensagensRecentes,
  };
  const jsonString = JSON.stringify(usuario, null, 2);

  const resposta = await fetch(API_URL + "/api/config/salvar", {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
      Authorization: "Bearer " + token,
    },
    body: jsonString,
  });
  if (resposta.status === 200) {
    configuracaoBuscar(email);
  }
  if (resposta.status === 401) return sessaoExpirou();
  return false;
}

async function configuracaoBuscar(email) {
  const usuario = {
    email: email,
  };
  const jsonString = JSON.stringify(usuario, null, 2);

  const resposta = await fetch(API_URL + "/api/config/buscar", {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
      Authorization: "Bearer " + token,
    },
    body: jsonString,
  });
  if (resposta.status === 200) {
    const dados = await resposta.json();
    document.querySelector('input[name="geral"]').checked = dados.contextoGeral;
    document.querySelector('input[name="pasta"]').checked = dados.contextoPasta;
    document.querySelector('input[name="conversa"]').checked = dados.contextoConversa;
    document.getElementById("palavrasGeral").value = dados.limitePalavrasGeral;
    document.getElementById("palavrasPasta").value = dados.limitePalavrasPasta;
    document.getElementById("palavrasConversa").value = dados.limitePalavrasConversa;
    document.getElementById("mensagensEnviadas").value = dados.mensagensRecentes;
  }
  if (resposta.status === 401) return sessaoExpirou();
  return false;
}
configuracaoBuscar(email);

async function enviarChave(chaveAPI, email, provedor) {
  const usuario = {
    email: email,
    apiKey: chaveAPI,
    provedor: provedor,
  };

  const jsonString = JSON.stringify(usuario, null, 2);

  const resposta = await fetch(API_URL + "/api/chaves", {
    method: "POST",
    headers: { "Content-Type": "application/json", Authorization: "Bearer " + token },
    body: jsonString,
  });
  if (resposta.status === 200) {
    const dados = await resposta.json();
    campoChave.value = "";
    mensagemApi.textContent = "Chave salva com sucesso.";
    carregarChaves();
  } else if (resposta.status === 400) {
    mensagemApi.textContent = await resposta.json();
  } else if (resposta.status === 500) {
    mensagemApi.textContent = "Não deu pra salvar a chave. Tente de novo.";
  }
  if (resposta.status === 401) return sessaoExpirou();
}

async function VerificaProvedor(chaveAPI) {
  const usuario = {
    apiKey: chaveAPI,
  };

  const jsonString = JSON.stringify(usuario, null, 2);

  const resposta = await fetch(API_URL + "/api/chaves/provedores", {
    method: "POST",
    headers: { "Content-Type": "application/json", Authorization: "Bearer " + token },
    body: jsonString,
  });
  if (resposta.status === 200) {
    const dados = await resposta.json();
    selecionarProvedor.innerHTML = "";

    if (Array.isArray(dados)) {
      for (const provedor of dados) {
        const opcao = document.createElement("option");
        opcao.value = provedor;
        opcao.textContent = provedor;
        selecionarProvedor.appendChild(opcao);
        selecionarProvedor.disabled = false;
      }
    } else {
      const opcao = document.createElement("option");
      opcao.value = dados;
      opcao.textContent = dados;
      selecionarProvedor.appendChild(opcao);
      selecionarProvedor.disabled = true;
    }
  }
  if (resposta.status === 401) return sessaoExpirou();
}

async function carregarChaves() {
  const resposta = await fetch(API_URL + "/api/modelos", {
    method: "GET",
    headers: { Authorization: "Bearer " + token },
  });
  if (resposta.status === 200) {
    const dados = await resposta.json();
    listaChaves.innerHTML = "";

    for (const provedor of dados.provedores) {
      const listaChave = document.createElement("li");
      const strong = document.createElement("strong");
      const span = document.createElement("span");

      strong.textContent = provedor.nome;
      span.textContent = provedor.modelos.length + " modelos";
      if (provedor.nome === "Tavily") {
        span.textContent = "Provedor para pesquisa";
      }
      if (provedor.nome === "Cloudflare") {
        span.textContent = "Provedor para imagens";
      }

      listaChave.appendChild(strong);
      listaChave.appendChild(span);
      listaChaves.appendChild(listaChave);
    }
  } else if (resposta.status === 400) {
    mensagemApi.textContent = await resposta.json();
  }
  if (resposta.status === 401) return sessaoExpirou();
}

carregarChaves();

perfil.addEventListener("click", (evento) => {
  const anterior = document.querySelector(".ativo");
  if (anterior) {
    anterior.classList.remove("ativo");
  }
  perfil.classList.add("ativo");
});

memoria.addEventListener("click", (evento) => {
  const anterior = document.querySelector(".ativo");
  if (anterior) {
    anterior.classList.remove("ativo");
  }
  memoria.classList.add("ativo");
});

chaves.addEventListener("click", (evento) => {
  const anterior = document.querySelector(".ativo");
  if (anterior) {
    anterior.classList.remove("ativo");
  }
  chaves.classList.add("ativo");
});

chavesAceitas.addEventListener("click", (evento) => {
  const anterior = document.querySelector(".ativo");
  if (anterior) {
    anterior.classList.remove("ativo");
  }
  chavesAceitas.classList.add("ativo");
});

escolherFoto.addEventListener("change", async (evento) => {
  const arquivo = escolherFoto.files[0];
  fotoEscolhida = await prepararFoto(arquivo);
});

salvarPerfil.addEventListener("click", async (evento) => {
  atualizarPerfil(email, fotoEscolhida, document.getElementById("nomeUsuario").value);
});

salvarMemoria.addEventListener("click", async (evento) => {
  configuracaoSalvar(
    email,
    geral.checked,
    pasta.checked,
    conversa.checked,
    Number(palavrasConversa.value),
    Number(palavrasPasta.value),
    Number(palavrasGeral.value),
    Number(mensagensEnviadas.value),
  );
});

salvarChave.addEventListener("click", () => {
  const chave = campoChave.value.trim();
  if (!chave) {
    mensagemApi.textContent = "Chave de API inválida ou nula.";
    return;
  }

  mensagemApi.textContent = "Salvando...";
  enviarChave(chave, email, selecionarProvedor.value);
});

cancelarChave.addEventListener("click", () => {
  campoChave.value = "";
  mensagemApi.textContent = "";
});
campoChave.addEventListener("input", () => {
  const chave = campoChave.value.trim();
  VerificaProvedor(chave);
});

function mascoteMarcado() {
  if (localStorage.getItem("mascote") === "false") {
    mostrarMascote.checked = false;
  }
}

mascoteMarcado();

mostrarMascote.addEventListener("change", () => {
  localStorage.setItem("mascote", mostrarMascote.checked);
});

const apagarConta = document.getElementById("apagarConta");
const janelaApagarConta = document.getElementById("janelaApagarConta");
const cancelarApagarConta = document.getElementById("cancelarApagarConta");
const confirmarApagarConta = document.getElementById("confirmarApagarConta");
const feedbackApagarConta = document.getElementById("feedbackApagarConta");

async function apagarPerfil(email) {
  const usuario = {
    email: email,
  };
  const jsonString = JSON.stringify(usuario, null, 2);

  const resposta = await fetch(API_URL + "/api/usuario/perfil/apagar", {
    method: "DELETE",
    headers: {
      "Content-Type": "application/json",
      Authorization: "Bearer " + token,
    },
    body: jsonString,
  });
  if (resposta.status === 200) {
    localStorage.removeItem("token");
    localStorage.removeItem("email");
    window.location.href = "../index.html";
  }
  if (resposta.status === 400 || resposta.status === 500) {
    feedbackApagarConta.textContent = "Não deu pra apagar a conta. Tente de novo.";
  }
  if (resposta.status === 401) return sessaoExpirou();
}

apagarConta.addEventListener("click", (evento) => {
  janelaApagarConta.showModal();
});

cancelarApagarConta.addEventListener("click", (evento) => {
  janelaApagarConta.close();
});

confirmarApagarConta.addEventListener("click", async (evento) => {
  apagarPerfil(email);
});
