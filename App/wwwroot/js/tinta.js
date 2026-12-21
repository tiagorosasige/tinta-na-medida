// A conta é feita no servidor. Aqui só se pede a página de novo quando um campo
// ou a cor muda, e se troca o que mudou, sem perder o foco nem a rolagem.
const formulario = document.getElementById("calculo");
let ultimoPedido = 0;

async function atualizar() {
    const pedido = ++ultimoPedido;
    const campos = new URLSearchParams(new FormData(formulario));
    campos.delete("__RequestVerificationToken"); // o token não vai para o endereço
    const url = "/?" + campos;

    try {
        const resposta = await fetch(url);
        if (!resposta.ok) throw new Error(resposta.status);
        const nova = new DOMParser().parseFromString(await resposta.text(), "text/html");
        if (pedido !== ultimoPedido) return; // chegou uma resposta antiga

        const novos = nova.querySelectorAll("[data-atualiza]");
        document.querySelectorAll("[data-atualiza]").forEach((atual, i) => atual.replaceWith(novos[i]));
        history.replaceState(null, "", url);
    } catch {
        location.href = url;
    }
}

document.addEventListener("change", (evento) => {
    // cliente e nome do ambiente não mudam a conta
    if (evento.target.form !== formulario || ["ClienteId", "Ambiente"].includes(evento.target.name)) return;
    atualizar();
});

formulario.addEventListener("submit", (evento) => {
    if (evento.submitter?.name === "guardar") return; // Guardar segue como envio normal
    evento.preventDefault();
    atualizar();
});
