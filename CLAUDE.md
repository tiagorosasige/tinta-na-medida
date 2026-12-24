# Tinta na Medida

App simples para loja de tintas, sobre o modelo de telas do Venda ERP (ASP.NET Core MVC, .NET 8, pasta `App`). É uma tela só: calcula quantas latas o cliente precisa para pintar o ambiente e mostra a parede com a cor escolhida.

## Tecnologia

- A tela é Razor, com HTML, CSS e SVG puros, e o mínimo de JavaScript.
- Nada de Angular, de outro framework ou de biblioteca nova.
- Não instale pacotes nem baixe programas.

## Limites

- Trabalhe só na pasta `tinta-na-medida`.
- Não altere a pasta `App/VendaERP.Core` nem o arquivo `App/GlobalData.cs`.
- Em `App/Program.cs`, não altere as linhas de `DBSettings`, `ConexoesPorLicenca`, `DBAccess` e `LicencaMiddleware`.
- Não abra o `appsettings.Local.json`.

## Como trabalhar

- O app já roda com `dotnet watch` na porta 5210. Não inicie outro.
- Não abra navegador: a página já fica aberta ao lado, na prévia do VS Code.
- Mude os arquivos pela edição normal, sem script no terminal.

## Modo de exemplo (`DADOS_DE_EXEMPLO=1`)

- Vale com `DADOS_DE_EXEMPLO=1`, em desenvolvimento. Os dados ficam só na memória.
- Só nesse modo, a página também precisa abrir e salvar dentro da prévia do VS Code, que não manda cookie.
- Fora desse modo, o comportamento normal de segurança não muda.
