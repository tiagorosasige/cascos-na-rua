// Campo Cliente: busca os nomes no servidor conforme a pessoa digita, uma vez a cada pausa na digitação.
// O cadastro do ERP nunca vem inteiro para a página.
(function () {
    var campo = document.getElementById('nome-do-cliente');
    var lista = document.getElementById('cadastro');
    if (!campo || !lista || !campo.dataset.busca) return;

    var ESPERA_MS = 300;
    var espera = null;
    var pedido = 0;

    campo.addEventListener('input', function () {
        clearTimeout(espera);
        espera = setTimeout(buscar, ESPERA_MS);
    });

    function buscar() {
        var meu = ++pedido;
        fetch(campo.dataset.busca + '?busca=' + encodeURIComponent(campo.value.slice(0, 200)), { headers: { Accept: 'application/json' } })
            .then(
                function (resposta) { return resposta.ok ? resposta.json() : null; },
                function () { return null; }) // sem rede: fica a lista que já está na tela
            .then(function (nomes) {
                // Resposta atrasada de uma busca antiga não troca a lista da busca nova.
                if (!Array.isArray(nomes) || meu !== pedido) return;

                lista.textContent = '';
                nomes.forEach(function (nome) {
                    var opcao = document.createElement('option');
                    opcao.value = nome;
                    lista.appendChild(opcao);
                });
            });
    }
})();
