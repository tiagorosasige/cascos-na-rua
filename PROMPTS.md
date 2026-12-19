# Pedidos feitos ao Claude

Cada pedido digitado no VS Code para criar este projeto, na ordem, com a data e a hora do envio e o texto inteiro.

## Pedido 1, 19/12/2026 às 18:03:32

Leia a pasta cascos-na-rua. Ela tem o modelo de telas do Venda ERP. Vamos fazer um app bem simples para depósito de bebidas: uma tela só, que mostra quantos cascos vazios cada cliente ainda precisa devolver. Me explique em poucas linhas como você faria. Ainda não programe.

## Pedido 2, 19/12/2026 às 18:04:58

Crie um CLAUDE.md com as regras. A tela é Razor, com HTML, CSS e SVG puros, e o mínimo de JavaScript. Nada de Angular, de outro framework ou de biblioteca nova. Trabalhe só nesta pasta. Não altere a pasta VendaERP.Core, nem as linhas DBSettings e DBAccess do Program.cs. Não abra o appsettings.json. O app já roda com dotnet watch na porta 5210, então não inicie outro. Não abra navegador, a página já fica aberta aqui ao lado. Mude os arquivos pela edição normal, sem script no terminal. Não instale pacotes nem baixe programas. Com DADOS_DE_EXEMPLO=1, em desenvolvimento, os dados ficam só na memória. Só nesse modo, a página também precisa abrir e salvar dentro da prévia do VS Code, que não manda cookie.

## Pedido 3, 19/12/2026 às 18:05:42

Agora a página. Deixe só uma, abrindo direto no início, com o título Cascos na Rua. Troque a barra cinza do modelo por um topo próprio, e tire os exemplos do menu. O HTML fica na View, e o CSS em um arquivo próprio.

## Pedido 4, 19/12/2026 às 18:08:03

Desenhe a tela. Cada cliente é uma linha, com engradados vistos de cima, em SVG: 24 furos por engradado, em 4 por 6. Cada casco que está com o cliente é uma garrafa âmbar no furo, e o resto do furo fica vazio. Do lado, o nome, o total de cascos e há quantos dias está com eles. Quem deve há mais tempo vem primeiro. No topo, um número grande: total de cascos na rua. Cores: fundo branco, verde escuro, âmbar só nas garrafas, e vermelho só para quem passou de 30 dias. Sem degradê. Use a fonte Inter, que já está em App/wwwroot/fontes. Crie seis clientes de exemplo.

## Pedido 5, 19/12/2026 às 18:09:40

Agora os botões, com a conta no servidor, em C#. Em cada cliente, um campo de quantidade e dois botões: Levou, que soma, e Devolveu, que tira. O desenho muda na hora. Ninguém devolve mais do que levou: se tentar, mostre o aviso na própria linha. Devolveu tudo, sai da lista. Um botão no topo inclui cliente novo, com a quantidade que ele levou.

## Pedido 6, 19/12/2026 às 18:13:51

Grave no banco do ERP, em uma coleção própria, usando o DBAccess, guardando cada saída e cada devolução com a data. O cliente vem do cadastro do ERP, só para leitura. Os dias contam da saída mais antiga que ainda não voltou. Dois cliques seguidos no mesmo botão contam uma vez só. Use o horário de Brasília.

## Pedido 7, 19/12/2026 às 18:16:27

Por último, crie um projeto Testes, pequeno e sem banco de dados: levou e devolveu parte, devolver mais do que levou, devolver tudo e os dias contados da saída mais antiga. A referência ao MongoDB.Bson tem que seguir a configuração do build, Debug ou Release. Compile tudo e me diga o resultado.
