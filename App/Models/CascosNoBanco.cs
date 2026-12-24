using MongoDB.Bson;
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

        //O banco descarta quem não tem nome, filtra pelo texto digitado, ordena e corta no teto.
        //O BuscaTexto limita o tamanho do texto e trata os caracteres especiais; texto vazio não filtra
        public List<ClienteErp> Clientes(string? busca)
        {
            var filtro = Builders<DtoPessoa>.Filter;
            return _db._repositoryPessoa.Collection
                .Find(filtro.Eq(x => x.Cliente, true)
                    & filtro.Ne(x => x.NomeFantasia, null)
                    & filtro.Ne(x => x.NomeFantasia, "")
                    & BuscaTexto.Filtro<DtoPessoa>(busca, x => x.NomeFantasia))
                .SortBy(x => x.NomeFantasia)
                .Limit(Limites.ClientesNaBusca)
                .Project(x => new { x.Id, x.NomeFantasia, x.Codigo })
                .ToList()
                .Where(x => !string.IsNullOrWhiteSpace(x.NomeFantasia))
                .Select(x => new ClienteErp(x.Id, x.NomeFantasia.Trim(), x.Codigo))
                .ToList();
        }

        public List<ContaCascos> EmAberto() => Contas
            .Find(x => x.Saldo > 0)
            .SortBy(x => x.ClienteId)
            .Limit(Limites.ContasNaLista)
            .ToList();

        //A soma é feita pelo banco, sobre todas as contas em aberto
        public int TotalEmAberto()
        {
            var soma = Contas.Aggregate()
                .Match(x => x.Saldo > 0)
                .Group(new BsonDocument { { "_id", BsonNull.Value }, { "Total", new BsonDocument("$sum", "$Saldo") } })
                .FirstOrDefault();
            return soma == null ? 0 : soma["Total"].ToInt32();
        }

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
