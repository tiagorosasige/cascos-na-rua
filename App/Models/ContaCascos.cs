using MongoDB.Bson.Serialization.Attributes;

namespace App.Models
{
    ///<summary>
    ///Cliente do cadastro do ERP. Só para leitura
    ///</summary>
    public record ClienteErp(string Id, string Nome, string? Codigo);

    ///<summary>
    ///Uma saída ou uma devolução
    ///</summary>
    public class Movimento
    {
        public const string Saida = "Saida";
        public const string Devolucao = "Devolucao";

        //Identifica o envio do formulário, para o segundo clique não contar de novo
        public string Chave { get; set; } = "";
        public string Tipo { get; set; } = "";
        public int Cascos { get; set; }
        //Instante em UTC, que é como o MongoDB guarda
        public DateTime DataHora { get; set; }
        //Dia em Brasília, no formato aaaa-MM-dd
        public string Dia { get; set; } = "";
    }

    ///<summary>
    ///Documento da coleção CascosNaRua: um por cliente, com todo o histórico
    ///</summary>
    public class ContaCascos
    {
        [BsonId]
        public string ClienteId { get; set; } = "";
        public string Cliente { get; set; } = "";
        public int Saldo { get; set; }
        //Muda a cada gravação, para duas gravações ao mesmo tempo não se sobreporem
        public int Versao { get; set; }
        public List<Movimento> Movimentos { get; set; } = new();

        ///<summary>
        ///Dia da saída mais antiga que ainda não voltou. As devoluções abatem primeiro as mais antigas
        ///</summary>
        public DateTime? DiaMaisAntigoEmAberto()
        {
            var devolvidos = Movimentos.Where(x => x.Tipo == Movimento.Devolucao).Sum(x => x.Cascos);
            foreach (var saida in Movimentos.Where(x => x.Tipo == Movimento.Saida))
            {
                if (saida.Cascos > devolvidos)
                    return DateTime.ParseExact(saida.Dia, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
                devolvidos -= saida.Cascos;
            }
            return null;
        }
    }
}
