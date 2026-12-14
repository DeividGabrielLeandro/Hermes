const memoria = document.getElementById("memoria");
const perfil = document.getElementById("perfil");
const chaves = document.getElementById("chaves");
const email = sessionStorage.getItem("email");
const token = sessionStorage.getItem("token");
let escolherFoto = document.getElementById("escolherFoto");
let salvarPerfil = document.getElementById("salvarPerfil");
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
    document.getElementById("nomeUsuario").textContent = nomeUsuario;
    4;

    if (dados.fotoURL != null) {
      document.querySelector(".perfilAvatar .avatar").innerHTML = `<img src="${dados.fotoURL}" alt="Sua foto">`;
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

async function configuracao(acao, email, idConversa, novoTitulo) {
  const usuario = {
    acao: acao,
    email: email,
    idConversa: idConversa,
    novoTitulo: novoTitulo,
  };
  const jsonString = JSON.stringify(usuario, null, 2);

  const resposta = await fetch(API_URL + "/api/conversas/opcoes", {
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
  atualizarPerfil(email, fotoEscolhida, nomeUsuario);
});
