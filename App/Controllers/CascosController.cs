using App.Models;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;
using VendaERP.Core;

namespace App.Controllers
{
    //Sem cache: voltar no navegador tem que trazer um formulário novo, com outra chave
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class CascosController : Controller
    {
        private static readonly Lazy<CascosEmMemoria> _memoria = new(() => new CascosEmMemoria());

        private const int NomeMaximo = 200;

        //Id do cliente: o do cadastro do ERP (24 letras e números) ou o do modo de exemplo ("exemplo-3")
        private static readonly Regex IdDoCliente = new(@"^[A-Za-z0-9-]{1,40}\z", RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(200));

        //O que a lista acrescenta ao nome repetido. Sai antes de buscar no cadastro
        private static readonly Regex CodigoNoNome = new(@"\s*\(código [^()]*\)\z", RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(200));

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

        ///<summary>
        ///Nomes do cadastro para o campo Cliente, buscados conforme a pessoa digita
        ///</summary>
        [HttpGet("clientes")]
        public IActionResult Clientes(string? busca) =>
            Json(_cascos.Cadastro(Termo(busca)).Keys.OrderBy(x => x).ToList());

        [HttpPost("movimentar")]
        public async Task<IActionResult> Movimentar(string? id, string? quantidade, string? acao, string? chave)
        {
            if (!await EnvioValido() || id == null || !IdDoCliente.IsMatch(id) || !Guid.TryParse(chave, out _) || (acao != "levou" && acao != "devolveu"))
                return BadRequest();

            string? aviso;
            if (!Ler(quantidade, out var cascos))
                aviso = AvisoDaQuantidade;
            else if (acao == "levou")
                aviso = _cascos.Levou(id, cascos, $"{chave}-{acao}");
            else
                aviso = _cascos.Devolveu(id, cascos, $"{chave}-{acao}");

            return aviso == null ? Voltar(id) : Tela(new Aviso(aviso, id, null, quantidade));
        }

        [HttpPost("incluir")]
        public async Task<IActionResult> Incluir(string? nome, string? quantidade, string? chave)
        {
            if (!await EnvioValido() || !Guid.TryParse(chave, out _) || nome?.Length > NomeMaximo)
                return BadRequest();

            var id = "";
            string? aviso;
            //Busca no cadastro só os clientes com o nome digitado, e confere o rótulo inteiro
            if (!_cascos.Cadastro(Termo(nome)).TryGetValue(nome?.Trim() ?? "", out var cliente))
                aviso = "Escolha um cliente do cadastro do ERP.";
            else if (!Ler(quantidade, out var cascos))
                aviso = AvisoDaQuantidade;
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

        private static readonly string AvisoDaQuantidade = $"Digite uma quantidade inteira, de 1 a {Cascos.MaximoPorCliente}.";

        private static bool Ler(string? texto, out int quantidade) =>
            int.TryParse(texto, out quantidade) && quantidade >= 1 && quantidade <= Cascos.MaximoPorCliente;

        private static string? Termo(string? digitado)
        {
            if (string.IsNullOrWhiteSpace(digitado) || digitado.Length > NomeMaximo)
                return null;

            return CodigoNoNome.Replace(digitado.Trim(), "").Trim();
        }

        //Redireciona (e volta à linha do cliente) para que recarregar a página não repita o lançamento
        private IActionResult Voltar(string id) => RedirectToAction(nameof(Index), null, null, $"cliente-{id}");

        private IActionResult Tela(Aviso? aviso = null)
        {
            var saldos = _cascos.Saldos();

            //Se o cliente do aviso já saiu da lista, o aviso não tem linha onde aparecer
            if (aviso?.ClienteId != null && !saldos.Any(x => x.Id == aviso.ClienteId))
                aviso = null;

            //O campo Cliente começa com os clientes do nome que já foi digitado, ou com os primeiros do cadastro
            var cadastro = _cascos.Cadastro(Termo(aviso?.Nome)).Keys;
            return View(nameof(Index), new CascosModel(saldos, _cascos.Total(), cadastro, !_dadosDeExemplo, aviso));
        }
    }
}
