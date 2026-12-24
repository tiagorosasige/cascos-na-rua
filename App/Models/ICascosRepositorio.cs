namespace App.Models
{
    ///<summary>
    ///Tetos das consultas, iguais no banco e no modo de exemplo
    ///</summary>
    public static class Limites
    {
        ///<summary>
        ///Clientes que a busca do cadastro devolve: o cadastro nunca vem inteiro
        ///</summary>
        public const int ClientesNaBusca = 50;

        ///<summary>
        ///Contas em aberto que a tela desenha de uma vez
        ///</summary>
        public const int ContasNaLista = 500;
    }

    public interface ICascosRepositorio
    {
        ///<summary>
        ///Clientes do cadastro com o texto no nome, em ordem de nome, até o teto da busca. Sem texto, os primeiros
        ///</summary>
        List<ClienteErp> Clientes(string? busca);

        ///<summary>
        ///Contas com cascos a devolver, até o teto da lista
        ///</summary>
        List<ContaCascos> EmAberto();

        ///<summary>
        ///Soma dos cascos de todas as contas em aberto, inclusive as que passam do teto da lista
        ///</summary>
        int TotalEmAberto();

        ContaCascos? Buscar(string clienteId);

        ///<returns>false se outra gravação passou na frente desta</returns>
        bool Salvar(ContaCascos conta, int versaoLida);
    }
}
