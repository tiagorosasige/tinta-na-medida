# Pedidos feitos ao Claude

Cada pedido digitado no VS Code para criar este projeto, na ordem, com a data e a hora do envio e o texto inteiro.

## Pedido 1, 19/12/2026 às 18:57:37

Leia a pasta tinta-na-medida. Ela tem o modelo de telas do Venda ERP. Vamos fazer um app bem simples para loja de tintas: uma tela só, que calcula quantas latas o cliente precisa para pintar o ambiente, e mostra a parede já com a cor escolhida. Me explique em poucas linhas como você faria. Ainda não programe.

## Pedido 2, 19/12/2026 às 18:59:00

Crie um CLAUDE.md com as regras. A tela é Razor, com HTML, CSS e SVG puros, e o mínimo de JavaScript. Nada de Angular, de outro framework ou de biblioteca nova. Trabalhe só nesta pasta. Não altere a pasta VendaERP.Core, nem as linhas DBSettings e DBAccess do Program.cs. Não abra o appsettings.json. O app já roda com dotnet watch na porta 5210, então não inicie outro. Não abra navegador, a página já fica aberta aqui ao lado. Mude os arquivos pela edição normal, sem script no terminal. Não instale pacotes nem baixe programas. Com DADOS_DE_EXEMPLO=1, em desenvolvimento, os dados ficam só na memória. Só nesse modo, a página também precisa abrir e salvar dentro da prévia do VS Code, que não manda cookie.

## Pedido 3, 19/12/2026 às 18:59:44

Agora a página. Deixe só uma, abrindo direto no início, com o título Tinta na Medida. Troque a barra cinza do modelo por um topo próprio, com a quantidade de latas bem grande, e tire os exemplos do menu. O HTML fica na View, e o CSS em um arquivo próprio.

## Pedido 4, 19/12/2026 às 19:02:24

Desenhe a tela. À esquerda, um quarto em SVG, com três paredes em perspectiva, piso, uma porta e uma janela. As paredes ficam pintadas com a cor escolhida. Embaixo, uma cartela com doze cores, como leque de loja. À direita, os campos: largura, comprimento e altura do ambiente, portas, janelas e demãos. O resultado aparece como latas desenhadas, 18 litros, 3,6 litros e 900 ml. Cores: fundo branco e preto no texto, porque quem dá a cor é a tinta. Sem degradê. Use a fonte Inter, que já está em App/wwwroot/fontes.

## Pedido 5, 19/12/2026 às 19:04:30

Agora a conta, no servidor, em C#. Área das quatro paredes, menos 1,6 metro quadrado por porta e 1,5 por janela. Vezes as demãos, dividido pelo rendimento de 10 metros quadrados por litro. Depois, escolha as latas de 18, 3,6 e 0,9 litros que cobrem o total com a menor sobra, e no empate, com menos latas. Mostre a área, os litros e a sobra. Trocar a cor ou a medida atualiza a tela.

## Pedido 6, 19/12/2026 às 19:06:05

Grave no banco do ERP, em uma coleção própria, usando o DBAccess. Um botão Guardar salva o cálculo com a data, o cliente, o nome do ambiente, as medidas, a cor e as latas. O cliente vem do cadastro do ERP, só para leitura. Mostre os últimos cálculos embaixo, cada um com uma amostra da cor, e o clique abre de novo. Clique repetido em Guardar conta uma vez só. Use o horário de Brasília.

## Pedido 7, 19/12/2026 às 19:09:17

Por último, crie um projeto Testes, pequeno e sem banco de dados: área com porta e janela, duas demãos, escolha das latas e medida inválida. A referência ao MongoDB.Bson tem que seguir a configuração do build, Debug ou Release. Compile tudo e me diga o resultado.
