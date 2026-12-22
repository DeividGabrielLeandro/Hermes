const barraDigitar = document.querySelector(".enviarMensagem");
const mascote = document.getElementById("mascote");
const areaChat = document.querySelector(".ChatBot").getBoundingClientRect();
let lado = "";
const minPassos = 3;
const maxPassos = 40;
const pixelsAndar = 8;
const pixelsCair = 8;
const quadros = 4;
let posX = mascote.getBoundingClientRect().left;
let posY = 0;
let frame = 0;
let segurando = false;
let caindo = false;
let relogioSegurando = null;
let relogioCaindo = null;
let relogioLevantando = null;
let chaoAlvo = null;
const barra = barraDigitar.getBoundingClientRect();
const emCimaDaBarra = posX + 61 > barra.left && posX < barra.right && posY + 58 <= barra.top;
let chaoBarra = null;

mascote.addEventListener("mousedown", () => {
  segurando = true;
  caindo = false;

  relogioSegurando = setInterval(() => {
    frame++;
    if (frame > 4) frame = 1;
    mascote.src = "../images/hermesMascote/perna-" + frame + ".png";
  }, 500);
});

document.addEventListener("mousemove", (e) => {
  if (!segurando) return;

  posX = e.clientX - 30;
  posY = e.clientY - 29;
  mascote.style.left = posX + "px";
  mascote.style.top = posY + "px";
});

document.addEventListener("mouseup", (e) => {
  if (!segurando) return;
  segurando = false;
  caindo = true;

  const barra = barraDigitar.getBoundingClientRect();
  const emCimaDaBarra = posX + 61 > barra.left && posX < barra.right && posY + 58 <= barra.top;

  if (emCimaDaBarra) {
    chaoBarra = emCimaDaBarra;
    chaoAlvo = barra.top - 58;
  } else chaoAlvo = window.innerHeight - 58;

  clearInterval(relogioSegurando);
  hermesCaindo();
});

function hermesParado() {
  let animacao = "parado";
  if (sortearPassos(0, 1) === 1) animacao = "perna";

  const relogioParado = setInterval(() => {
    if (segurando || caindo) {
      clearInterval(relogioParado);
      return;
    }
    frame++;
    if (frame > 4) frame = 1;
    mascote.src = "../images/hermesMascote/" + animacao + "-" + frame + ".png";
  }, 500);

  return relogioParado;
}
function hermesLevantando() {
  frame = 0;
  const relogioLevantando = setInterval(() => {
    if (segurando || caindo) {
      clearInterval(relogioLevantando);
      return;
    }
    const levantar = ["chao-1", "chao-2", "chao-3", "levantando-1", "levantando-2", "levantando-3", "levantando-4"];
    frame++;

    if (frame > 7) {
      clearInterval(relogioLevantando);
      andar(sortearPassos(minPassos, maxPassos));
      return;
    }
    mascote.src = "../images/hermesMascote/" + levantar[frame - 1] + ".png";
  }, 300);

  return relogioLevantando;
}

function hermesCaindo() {
  relogioCaindo = setInterval(() => {
    if (segurando) {
      clearInterval(relogioCaindo);
      return;
    }

    frame++;
    if (frame > 4) frame = 1;
    mascote.src = "../images/hermesMascote/caindo-" + frame + ".png";

    posY += pixelsCair;
    mascote.style.top = posY + "px";

    if (posY >= chaoAlvo) {
      segurando = false;
      caindo = false;
      clearInterval(relogioCaindo);
      posY = chaoAlvo;
      mascote.style.top = posY + "px";
      hermesLevantando();
    }
  }, 50);

  return relogioCaindo;
}
function EncostouBorda() {
  if (posX + pixelsAndar > areaChat.right - 61 || posX - pixelsAndar < areaChat.left) {
    return true;
  }
}

function sortearPassos(min, max) {
  min = Math.ceil(min);
  max = Math.floor(max);

  let passosSorteados = Math.floor(Math.random() * (max - min + 1)) + min;
  return passosSorteados;
}

function sortearLado() {
  min = Math.ceil(0);
  max = Math.floor(1);

  let ladoSorteado = Math.floor(Math.random() * (max - min + 1)) + min;
  if (ladoSorteado === 0) {
    lado = "esquerda";
  } else if (ladoSorteado === 1) {
    lado = "direita";
  }
}

function andar(passosSorteados) {
  if (localStorage.getItem("mascote") === "false") {
    mascote.hidden = true;
    return;
  }
  if (segurando || caindo) return;

  sortearLado();
  if (posX + pixelsAndar > areaChat.right - 61) lado = "esquerda";
  if (posX - pixelsAndar < areaChat.left) lado = "direita";

  if (lado === "esquerda") mascote.classList.add("esquerda");
  else mascote.classList.remove("esquerda");

  const relogio = setInterval(() => {
    if (segurando || caindo) {
      clearInterval(relogio);
      return;
    }

    if (lado === "direita") {
      posX += pixelsAndar;
      mascote.style.left = posX + "px";

      if (EncostouBorda()) {
        clearInterval(relogio);

        const relogioParado = hermesParado();

        setTimeout(() => {
          clearInterval(relogioParado);
          andar(sortearPassos(minPassos, maxPassos));
        }, 4000);
      }

      const barra = barraDigitar.getBoundingClientRect();
      if (chaoBarra && (posX + 30 < barra.left || posX + 30 > barra.right)) {
        caindo = true;

        chaoAlvo = window.innerHeight - 58;
        chaoBarra = false;

        hermesCaindo();
      }
      frame++;

      if (frame > 8) frame = 1;
      mascote.src = "../images/hermesMascote/andar-" + frame + ".png";
    } else if (lado === "esquerda") {
      posX -= pixelsAndar;
      mascote.style.left = posX + "px";

      if (EncostouBorda()) {
        clearInterval(relogio);

        const relogioParado = hermesParado();

        setTimeout(() => {
          clearInterval(relogioParado);
          andar(sortearPassos(minPassos, maxPassos));
        }, 4000);
      }

      const barra = barraDigitar.getBoundingClientRect();
      if (chaoBarra && (posX + 30 < barra.left || posX + 30 > barra.right)) {
        caindo = true;

        chaoAlvo = window.innerHeight - 58;
        chaoBarra = false;

        hermesCaindo();
      }

      frame++;
      if (frame > 8) frame = 1;
      mascote.src = "../images/hermesMascote/andar-" + frame + ".png";
    }
    passosSorteados--;
    if (passosSorteados === 0) {
      clearInterval(relogio);

      const relogioParado = hermesParado();

      setTimeout(() => {
        clearInterval(relogioParado);
        andar(sortearPassos(minPassos, maxPassos));
      }, 4000);
    }
  }, 150);
}

andar(sortearPassos(minPassos, maxPassos));
