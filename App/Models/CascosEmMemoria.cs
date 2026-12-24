using MongoDB.Bson;
using MongoDB.Bson.Serialization;

namespace App.Models
{
    ///<summary>
    ///Modo de exemplo: os dados ficam só na memória, com clientes inventados
    ///</summary>
    public class CascosEmMemoria : ICascosRepositorio
    {
        private readonly object _trava = new();
        private readonly Dictionary<string, ContaCascos> _contas = new();
        private readonly List<ClienteErp> _clientes = new();

        public CascosEmMemoria()
        {
            Criar("Bar do Zeca", 31, 52);
            Criar("Mercadinho São José", 48, 41);
            Criar("Lanchonete da Praça", 7, 33);
            Criar("Restaurante Sabor Caseiro", 24, 30);
            Criar("Distribuidora Boa Vista", 60, 12);
            Criar("Cantina da Dona Lourdes", 5, 3);
            //No cadastro, mas sem cascos
            Criar("Adega do Porto");
            Criar("Boteco da Esquina");
            Criar("Pizzaria Bela Massa");
        }

        public List<ClienteErp> Clientes(string? busca) => _clientes
            .Where(x => string.IsNullOrWhiteSpace(busca) || x.Nome.Contains(busca.Trim(), StringComparison.CurrentCultureIgnoreCase))
            .OrderBy(x => x.Nome, StringComparer.CurrentCultureIgnoreCase)
            .Take(Limites.ClientesNaBusca)
            .ToList();

        public List<ContaCascos> EmAberto()
        {
            lock (_trava)
                return _contas.Values.Where(x => x.Saldo > 0).Take(Limites.ContasNaLista).Select(Copia).ToList();
        }

        public int TotalEmAberto()
        {
            lock (_trava)
                return _contas.Values.Where(x => x.Saldo > 0).Sum(x => x.Saldo);
        }

        public ContaCascos? Buscar(string clienteId)
        {
            lock (_trava)
                return _contas.TryGetValue(clienteId, out var conta) ? Copia(conta) : null;
        }

        public bool Salvar(ContaCascos conta, int versaoLida)
        {
            lock (_trava)
            {
                var atual = _contas.TryGetValue(conta.ClienteId, out var guardada) ? guardada.Versao : 0;
                if (atual != versaoLida)
                    return false;

                _contas[conta.ClienteId] = Copia(conta);
                return true;
            }
        }

        //Como no banco: quem lê recebe uma cópia
        private static ContaCascos Copia(ContaCascos conta) => BsonSerializer.Deserialize<ContaCascos>(conta.ToBson());

        private void Criar(string nome, int cascos = 0, int diasAtras = 0)
        {
            var id = $"exemplo-{_clientes.Count + 1}";
            _clientes.Add(new ClienteErp(id, nome, null));
            if (cascos == 0)
                return;

            var quando = DateTime.UtcNow.AddDays(-diasAtras);
            _contas[id] = new ContaCascos
            {
                ClienteId = id,
                Cliente = nome,
                Saldo = cascos,
                Versao = 1,
                Movimentos = { new Movimento { Tipo = Movimento.Saida, Cascos = cascos, DataHora = quando, Dia = Brasilia.Dia(quando).ToString("yyyy-MM-dd") } }
            };
        }
    }
}
