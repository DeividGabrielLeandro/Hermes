const memoria = document.getElementById("memoria");
const perfil = document.getElementById("perfil");
const chaves = document.getElementById("chaves");
const email = sessionStorage.getItem("email");
const token = sessionStorage.getItem("token");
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
let nomeUsuario;
let fotoEscolhida = null;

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
