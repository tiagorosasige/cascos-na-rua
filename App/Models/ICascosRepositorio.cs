namespace App.Models
{
    public interface ICascosRepositorio
    {
        List<ClienteErp> Clientes();

        ///<summary>
        ///Contas com cascos a devolver
        ///</summary>
        List<ContaCascos> EmAberto();

        ContaCascos? Buscar(string clienteId);

        ///<returns>false se outra gravação passou na frente desta</returns>
        bool Salvar(ContaCascos conta, int versaoLida);
    }
}
