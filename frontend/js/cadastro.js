const erro = document.getElementById("form-erro");
const formulario = document.getElementById("cadastro");
const aceitarTermos = document.getElementById("aceitarTermos");
const criarConta = document.getElementById("criarConta");

// o botão de criar conta só funciona com a caixinha dos termos marcada
function liberarCadastro() {
  criarConta.disabled = !aceitarTermos.checked;
}

aceitarTermos.addEventListener("change", liberarCadastro);
liberarCadastro();

function senhaConfirmada(senha, senha_confirmada) {
  if (senha === senha_confirmada) {
    erro.textContent = "";
    return true;
  } else {
    erro.textContent = "As senhas digitadas estão diferentes";
    return false;
  }
}

async function enviarJSON(nome, email, senha) {
  const usuario = {
    nome: nome,
    email: email,
    senha: senha,
  };

  const jsonString = JSON.stringify(usuario, null, 2);

  const resposta = await fetch(API_URL + "/api/usuarios", {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: jsonString,
  });
  if (resposta.status === 409) {
    erro.textContent = "Esse Email já está em uso, tente outro.";
  } else if (resposta.status === 200) {
    window.location.href = "verificar-codigo.html";
    sessionStorage.setItem("email", email);
    sessionStorage.setItem("tipoCodigo", "verificar_email");
  }
}

formulario.addEventListener("submit", (evento) => {
  evento.preventDefault();

  const nome = document.getElementById("nome").value;
  const email = document.getElementById("email").value;
  const senha = document.getElementById("senha").value;
  const senha_confirmada = document.getElementById("confirmar-senha").value;

  if (senhaConfirmada(senha, senha_confirmada)) {
    enviarJSON(nome, email, senha);
  }
});
