namespace App.Models
{
    ///<summary>
    ///A conta dos cascos, igual para o banco e para o modo de exemplo
    ///</summary>
    public class Cascos
    {
        ///<summary>
        ///Teto por cliente, para um número digitado errado não desenhar milhares de engradados
        ///</summary>
        public const int MaximoPorCliente = 999;

        ///<summary>
        ///Tamanho máximo da chave que identifica o envio do formulário
        ///</summary>
        public const int ChaveMaxima = 80;

        private readonly ICascosRepositorio _repositorio;

        public Cascos(ICascosRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        public List<SaldoCliente> Saldos() =>
            _repositorio.EmAberto()
                .Select(x => new SaldoCliente(x.ClienteId, x.Cliente, x.Saldo, x.DiaMaisAntigoEmAberto() ?? Brasilia.Hoje))
                .ToList();

        ///<summary>
        ///Cascos na rua, somando todas as contas em aberto
        ///</summary>
        public int Total() => _repositorio.TotalEmAberto();

        ///<summary>
        ///Clientes do cadastro pelo texto que aparece na lista. Nomes repetidos levam o código junto.
        ///Com busca, só os que têm o texto no nome; o cadastro nunca vem inteiro
        ///</summary>
        public Dictionary<string, ClienteErp> Cadastro(string? busca = null)
        {
            var cadastro = new Dictionary<string, ClienteErp>(StringComparer.CurrentCultureIgnoreCase);
            foreach (var grupo in _repositorio.Clientes(busca).GroupBy(x => x.Nome, StringComparer.CurrentCultureIgnoreCase))
                foreach (var cliente in grupo)
                {
                    var rotulo = grupo.Count() == 1
                        ? cliente.Nome
                        : $"{cliente.Nome} (código {(string.IsNullOrWhiteSpace(cliente.Codigo) ? cliente.Id : cliente.Codigo)})";
                    cadastro.TryAdd(rotulo, cliente);
                }
            return cadastro;
        }

        ///<returns>O aviso, ou null se deu certo</returns>
        public string? Levou(string clienteId, int cascos, string chave) =>
            Registrar(clienteId, cascos, chave, conta =>
            {
                if (conta.Saldo == 0)
                    return "Esse cliente já saiu da lista.";
                return Somar(conta, cascos, chave);
            });

        ///<returns>O aviso, ou null se deu certo</returns>
        public string? Devolveu(string clienteId, int cascos, string chave) =>
            Registrar(clienteId, cascos, chave, conta =>
            {
                if (conta.Saldo == 0)
                    return "Esse cliente já saiu da lista.";
                if (cascos > conta.Saldo)
                    return $"{conta.Cliente} está com {conta.Saldo}. Não dá para devolver {cascos}.";

                Anotar(conta, Movimento.Devolucao, cascos, chave);
                conta.Saldo -= cascos;
                return null;
            });

        ///<summary>
        ///Coloca na lista um cliente do cadastro que não está com cascos
        ///</summary>
        ///<returns>O aviso, ou null se deu certo</returns>
        public string? Incluir(ClienteErp cliente, int cascos, string chave) =>
            Registrar(cliente.Id, cascos, chave, conta =>
            {
                if (conta.Saldo > 0)
                    return $"{cliente.Nome} já está na lista. Use o botão Levou na linha do cliente.";

                conta.Cliente = cliente.Nome;
                return Somar(conta, cascos, chave);
            });

        private static string? Somar(ContaCascos conta, int cascos, string chave)
        {
            if (cascos > MaximoPorCliente - conta.Saldo)
                return $"O máximo por cliente é {MaximoPorCliente} cascos.";

            Anotar(conta, Movimento.Saida, cascos, chave);
            conta.Saldo += cascos;
            return null;
        }

        private static void Anotar(ContaCascos conta, string tipo, int cascos, string chave)
        {
            var agora = DateTime.UtcNow;
            conta.Movimentos.Add(new Movimento { Chave = chave, Tipo = tipo, Cascos = cascos, DataHora = agora, Dia = Brasilia.Dia(agora).ToString("yyyy-MM-dd") });
        }

        //Lê, confere e grava. Se outra gravação passou na frente, lê e confere de novo
        private string? Registrar(string clienteId, int cascos, string chave, Func<ContaCascos, string?> mudar)
        {
            //Zero ou negativo viraria um movimento sem efeito, ou uma saída que diminui o saldo
            if (cascos < 1 || cascos > MaximoPorCliente)
                return $"A quantidade vai de 1 a {MaximoPorCliente} cascos.";
            if (string.IsNullOrWhiteSpace(clienteId) || string.IsNullOrWhiteSpace(chave) || chave.Length > ChaveMaxima)
                return "Não deu para gravar agora. Atualize a página e tente de novo.";

            for (var tentativa = 0; tentativa < 5; tentativa++)
            {
                var conta = _repositorio.Buscar(clienteId) ?? new ContaCascos { ClienteId = clienteId };

                //Segundo clique do mesmo envio: já está gravado
                if (conta.Movimentos.Any(x => x.Chave == chave))
                    return null;

                var aviso = mudar(conta);
                if (aviso != null)
                    return aviso;

                var versaoLida = conta.Versao++;
                if (_repositorio.Salvar(conta, versaoLida))
                    return null;
            }
            return "Não deu para gravar agora. Tente de novo.";
        }
    }
}
