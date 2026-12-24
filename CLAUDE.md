# Cascos na Rua

App simples para depósito de bebidas, feito sobre o modelo de telas do Venda ERP (ASP.NET Core MVC, .NET 8, em `App/`). É uma tela só, que mostra quantos cascos vazios cada cliente ainda precisa devolver.

## Tela

- Razor, com HTML, CSS e SVG puros.
- O mínimo de JavaScript.
- Nada de Angular, de outro framework ou de biblioteca nova.

## Onde mexer

- Trabalhe só na pasta `cascos-na-rua`.
- Não altere nada em `App/VendaERP.Core/` (inclui `Security/`) nem o arquivo `App/GlobalData.cs`.
- Em `App/Program.cs`, não altere as linhas de `DBSettings`, `ConexoesPorLicenca`, `DBAccess` e `LicencaMiddleware`.
- Não abra o `appsettings.Local.json`.

## Como trabalhar

- O app já roda com `dotnet watch` na porta 5210. Não inicie outro.
- Não abra navegador. A página já fica aberta ao lado.
- Mude os arquivos pela edição normal, sem script no terminal.
- Não instale pacotes nem baixe programas.

## Dados de exemplo

Com `DADOS_DE_EXEMPLO=1`, em desenvolvimento:

- Os dados ficam só na memória.
- A página precisa abrir e salvar dentro da prévia do VS Code, que não manda cookie. Então, nesse modo, abrir e salvar não podem depender de cookie (token antifalsificação, sessão, `TempData`), e a página precisa poder ser exibida dentro de um quadro (iframe).

Essa exceção para a prévia vale só nesse modo. Fora dele, as proteções continuam normais.
