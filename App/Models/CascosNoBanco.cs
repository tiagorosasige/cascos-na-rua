using MongoDB.Driver;
using VendaERP.Core;
using VendaERP.Core.Models;

namespace App.Models
{
    ///<summary>
    ///Banco do ERP. Grava só na coleção CascosNaRua; o cadastro de pessoas é só lido
    ///</summary>
    public class CascosNoBanco : ICascosRepositorio
    {
        private readonly DBAccess _db;

        public CascosNoBanco(DBAccess db)
        {
            _db = db;
        }

        private IMongoCollection<ContaCascos> Contas => _db.GetCollection<ContaCascos>("CascosNaRua");

        public List<ClienteErp> Clientes() =>
            _db._repositoryPessoa.Collection
                .Find(x => x.Cliente)
                .Project(x => new { x.Id, x.NomeFantasia, x.Codigo })
                .ToList()
                .Where(x => !string.IsNullOrWhiteSpace(x.NomeFantasia))
                .Select(x => new ClienteErp(x.Id, x.NomeFantasia.Trim(), x.Codigo))
                .ToList();

        public List<ContaCascos> EmAberto() => Contas.Find(x => x.Saldo > 0).ToList();

        public ContaCascos? Buscar(string clienteId) => Contas.Find(x => x.ClienteId == clienteId).FirstOrDefault();

        public bool Salvar(ContaCascos conta, int versaoLida)
        {
            if (versaoLida == 0)
            {
                try
                {
                    Contas.InsertOne(conta);
                    return true;
                }
                catch (MongoWriteException erro) when (erro.WriteError.Category == ServerErrorCategory.DuplicateKey)
                {
                    return false;
                }
            }

            return Contas.ReplaceOne(x => x.ClienteId == conta.ClienteId && x.Versao == versaoLida, conta).MatchedCount == 1;
        }
    }
}
