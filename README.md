# Cascos na Rua no Venda ERP

Uma tela só, para depósito de bebidas, que mostra quantos cascos vazios cada cliente ainda precisa devolver, e roda dentro do Venda ERP. Feita em ASP.NET Razor, C#, SVG e MongoDB, sem nenhum framework de tela, a partir do modelo oficial de telas customizadas.

**Veja o projeto sendo feito, do código ao app no ar:** https://youtu.be/Ao43qGckQgE

![Clientes com os engradados, do que deve há mais tempo para o mais recente](docs/1-lista.png)

## O que ele faz

- Cada cliente aparece com os engradados dele, vistos de cima. Cada garrafa é um casco que falta voltar.
- **Levou** soma e **Devolveu** tira. Ninguém devolve mais do que levou, e clique repetido conta uma vez só.
- Quem devolveu tudo sai da lista.
- **Cliente novo** busca o cliente no cadastro do ERP.

![Cliente novo](docs/2-cliente.png)

![No celular](docs/3-celular.png)

Os dias contam da saída mais antiga que ainda não voltou, no horário de Brasília. O cliente vem do ERP, só para leitura.

## Os pedidos feitos ao Claude

Estão todos em [PROMPTS.md](PROMPTS.md), com data, hora e o texto inteiro.

## Não altere a conexão com o banco

Deixe como estão:

- `App/VendaERP.Core/_Helpers/NAO_ALTERAR_DBSettings.cs`
- a pasta `App/VendaERP.Core/Security/` e o arquivo `App/GlobalData.cs`, que o painel troca sozinho no envio
- as linhas do `App/Program.cs` que registram `DBSettings`, `ConexoesPorLicenca`, `DBAccess` e `LicencaMiddleware`

Dentro do ERP, o aplicativo recebe a conexão da licença de quem abriu, e cada cliente usa a própria base. Se você mudar esses trechos, o aplicativo não grava.

## Ver com dados de exemplo

Não precisa de banco de dados. Instale o SDK do .NET 8 ou mais novo e rode:

```powershell
$env:DADOS_DE_EXEMPLO = '1'
dotnet watch --project App
```

Se você só tem uma versão mais nova do .NET, rode antes `$env:DOTNET_ROLL_FORWARD = 'Major'`.

A tela é uma página Razor. Mude o HTML na pasta `App/Views` e o navegador atualiza sozinho.

## Ligar na sua conta de teste

1. Copie `App/appsettings.Local.exemplo.json` para `App/appsettings.Local.json` e preencha com os dados da sua **conta de teste**, que você cria no Painel do Parceiro.
2. Rode sem a variável `DADOS_DE_EXEMPLO`.

O git já ignora o `appsettings.Local.json`. Ele fica só no seu computador: não envie para o GitHub e não inclua no .zip do projeto.

## Testes

Não precisam de banco de dados:

```powershell
dotnet run --project Testes
```

## Onde está cada coisa

| Pasta ou arquivo | Conteúdo |
|---|---|
| `App/Views` | A página, em Razor e SVG |
| `App/wwwroot` | CSS da tela e o JavaScript dos botões |
| `App/Controllers` | Rotas da lista, das saídas e das devoluções |
| `App/Models` | Conta dos cascos e gravação no banco |
| `App/VendaERP.Core` | Parte do modelo oficial, não altere |
| `Testes` | Testes das regras |

O primeiro commit é o modelo oficial e o segundo é o Cascos na Rua. A diferença entre os dois mostra tudo o que foi programado.

## Colocar no ar

1. No Painel do Parceiro, abra **Marketplace, Projetos** e crie o projeto. O nome só aceita letras, sem acento.
2. Envie o código em um arquivo `.zip` que leve só a pasta `App`, dentro de uma pasta com o nome do projeto, sem `bin`, `obj` e `appsettings.Local.json`. As outras pastas do repositório ficam de fora: a análise reprova o envio com outro arquivo de projeto além do `App.csproj`.
3. Cadastre o aplicativo, com preço, descrição, imagens e lugar no menu.
4. Aguarde a homologação, que leva até 24 horas.
5. Inclua o aplicativo no plano e marque na licença do cliente.

Quer criar o seu? https://devs.vendaerp.com.br

Todos os dados das imagens são fictícios.
