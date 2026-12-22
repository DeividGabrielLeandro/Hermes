const tokenSalvo = localStorage.getItem("token");

if (tokenSalvo) {
  window.location.href = "pages/chat.html"; 
}