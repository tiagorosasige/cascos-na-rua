using App.Models;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using VendaERP.Core;

namespace App.Controllers
{
    //Sem cache: voltar no navegador tem que trazer um formulário novo, com outra chave
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class CascosController : Controller
    {
        private static readonly Lazy<CascosEmMemoria> _memoria = new(() => new CascosEmMemoria());

        private readonly bool _dadosDeExemplo;
        private readonly IAntiforgery _antifalsificacao;
        private readonly Cascos _cascos;

        public CascosController(IConfiguration configuracao, IWebHostEnvironment ambiente, IAntiforgery antifalsificacao, IServiceProvider servicos)
        {
            _dadosDeExemplo = ambiente.IsDevelopment() && configuracao["DADOS_DE_EXEMPLO"] == "1";
            _antifalsificacao = antifalsificacao;
            //No modo de exemplo o DBAccess nem é criado
            _cascos = new Cascos(_dadosDeExemplo ? _memoria.Value : new CascosNoBanco(servicos.GetRequiredService<DBAccess>()));
        }

        public IActionResult Index() => Tela();

        [HttpPost("movimentar")]
        public async Task<IActionResult> Movimentar(string? id, string? quantidade, string? acao, string? chave)
        {
            if (!await EnvioValido() || string.IsNullOrEmpty(id) || string.IsNullOrEmpty(chave) || (acao != "levou" && acao != "devolveu"))
                return BadRequest();

            string? aviso;
            if (!Ler(quantidade, out var cascos))
                aviso = "Digite uma quantidade inteira, a partir de 1.";
            else if (acao == "levou")
                aviso = _cascos.Levou(id, cascos, $"{chave}-{acao}");
            else
                aviso = _cascos.Devolveu(id, cascos, $"{chave}-{acao}");

            return aviso == null ? Voltar(id) : Tela(new Aviso(aviso, id, null, quantidade));
        }

        [HttpPost("incluir")]
        public async Task<IActionResult> Incluir(string? nome, string? quantidade, string? chave)
        {
            if (!await EnvioValido() || string.IsNullOrEmpty(chave))
                return BadRequest();

            var id = "";
            string? aviso;
            if (!_cascos.Cadastro().TryGetValue(nome?.Trim() ?? "", out var cliente))
                aviso = "Escolha um cliente do cadastro do ERP.";
            else if (!Ler(quantidade, out var cascos))
                aviso = "Digite uma quantidade inteira, a partir de 1.";
            else
            {
                id = cliente.Id;
                aviso = _cascos.Incluir(cliente, cascos, chave);
            }

            return aviso == null ? Voltar(id) : Tela(new Aviso(aviso, null, nome, quantidade));
        }

        //O modo de exemplo roda sem cookie, e por isso sem token. Fora dele o token é obrigatório
        private async Task<bool> EnvioValido() =>
            _dadosDeExemplo || await _antifalsificacao.IsRequestValidAsync(HttpContext);

        private static bool Ler(string? texto, out int quantidade) =>
            int.TryParse(texto, out quantidade) && quantidade > 0;

        //Redireciona (e volta à linha do cliente) para que recarregar a página não repita o lançamento
        private IActionResult Voltar(string id) => RedirectToAction(nameof(Index), null, null, $"cliente-{id}");

        private IActionResult Tela(Aviso? aviso = null)
        {
            var saldos = _cascos.Saldos();

            //Se o cliente do aviso já saiu da lista, o aviso não tem linha onde aparecer
            if (aviso?.ClienteId != null && !saldos.Any(x => x.Id == aviso.ClienteId))
                aviso = null;

            return View(nameof(Index), new CascosModel(saldos, _cascos.Cadastro().Keys, !_dadosDeExemplo, aviso));
        }
    }
}
