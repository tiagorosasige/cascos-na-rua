namespace App.Models
{
    ///<summary>
    ///Cascos que estão com um cliente, e desde quando
    ///</summary>
    public record SaldoCliente(string Id, string Cliente, int Cascos, DateTime Desde)
    {
        public const int FurosPorEngradado = 24;
        public const int PrazoEmDias = 30;

        public int Dias => (Brasilia.Hoje - Desde).Days;

        public bool Atrasado => Dias > PrazoEmDias;

        public int Engradados => (Cascos + FurosPorEngradado - 1) / FurosPorEngradado;
    }

    ///<summary>
    ///Aviso de um pedido recusado, com o que foi digitado. Sem ClienteId, é do cliente novo
    ///</summary>
    public record Aviso(string Texto, string? ClienteId, string? Nome, string? Quantidade);

    public class CascosModel
    {
        ///<summary>
        ///Clientes que ainda precisam devolver cascos, de quem deve há mais tempo para o mais recente
        ///</summary>
        public List<SaldoCliente> Saldos { get; }

        ///<summary>
        ///Cascos na rua em todas as contas em aberto, somados pelo banco
        ///</summary>
        public int Total { get; }

        ///<summary>
        ///Nomes do cadastro, para escolher o cliente novo
        ///</summary>
        public List<string> Cadastro { get; }

        ///<summary>
        ///Só o modo de exemplo dispensa o token antifalsificação
        ///</summary>
        public bool UsaToken { get; }

        public Aviso? Aviso { get; }

        public CascosModel(IEnumerable<SaldoCliente> saldos, int total, IEnumerable<string> cadastro, bool usaToken, Aviso? aviso = null)
        {
            Total = total;
            Saldos = saldos.OrderBy(x => x.Desde)
                           .ThenBy(x => x.Cliente)
                           .ToList();
            Cadastro = cadastro.OrderBy(x => x).ToList();
            UsaToken = usaToken;
            Aviso = aviso;
        }
    }
}
