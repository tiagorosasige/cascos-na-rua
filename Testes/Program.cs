using App.Models;

//Cada teste começa com os clientes de exemplo, em memória. Sai com código 1 se algum falhar
var falhas = 0;
var total = 0;

const string Zeca = "exemplo-1"; //31 cascos há 52 dias
const string Adega = "exemplo-7"; //no cadastro, sem cascos

Testar("levou e devolveu parte", (cascos, _) =>
{
    var adega = cascos.Cadastro()["Adega do Porto"];
    Igual(null, cascos.Incluir(adega, 30, "1"));
    Igual(null, cascos.Levou(Adega, 12, "2"));
    Igual(null, cascos.Devolveu(Adega, 20, "3"));
    Igual(22, Saldo(cascos, Adega)!.Cascos);
});

Testar("devolver mais do que levou", (cascos, repositorio) =>
{
    Igual("Bar do Zeca está com 31. Não dá para devolver 32.", cascos.Devolveu(Zeca, 32, "1"));
    Igual(31, Saldo(cascos, Zeca)!.Cascos);
    Igual(1, repositorio.Buscar(Zeca)!.Movimentos.Count);
});

Testar("devolver tudo", (cascos, repositorio) =>
{
    Igual(null, cascos.Devolveu(Zeca, 31, "1"));
    Igual(null, Saldo(cascos, Zeca));
    //Sai da lista, mas o histórico fica
    Igual(2, repositorio.Buscar(Zeca)!.Movimentos.Count);
});

Testar("dias contados da saída mais antiga", (cascos, _) =>
{
    Igual(null, cascos.Levou(Zeca, 10, "1"));
    Igual(52, Saldo(cascos, Zeca)!.Dias);
    //Devolveu parte da saída antiga: ela continua em aberto
    Igual(null, cascos.Devolveu(Zeca, 30, "2"));
    Igual(52, Saldo(cascos, Zeca)!.Dias);
    //Voltou o último casco antigo: agora conta da saída de hoje
    Igual(null, cascos.Devolveu(Zeca, 1, "3"));
    Igual(0, Saldo(cascos, Zeca)!.Dias);
});

Console.WriteLine($"{total - falhas} de {total} testes passaram");
return falhas == 0 ? 0 : 1;

void Testar(string nome, Action<Cascos, CascosEmMemoria> teste)
{
    total++;
    try
    {
        var repositorio = new CascosEmMemoria();
        teste(new Cascos(repositorio), repositorio);
        Console.WriteLine($"ok     {nome}");
    }
    catch (Exception erro)
    {
        falhas++;
        Console.WriteLine($"FALHOU {nome}: {erro.Message}");
    }
}

static SaldoCliente? Saldo(Cascos cascos, string id) => cascos.Saldos().SingleOrDefault(x => x.Id == id);

static void Igual<T>(T esperado, T obtido)
{
    if (!EqualityComparer<T>.Default.Equals(esperado, obtido))
        throw new Exception($"esperava [{esperado}], veio [{obtido}]");
}
