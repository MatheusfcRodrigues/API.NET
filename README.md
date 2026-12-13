# HelpDesk TI – API de Chamados

## Como rodar
Requisito: SDK do .NET 10.

    cd api
    dotnet run --urls http://localhost:5173

- Tela: http://localhost:5173/chamados
- Swagger: http://localhost:5173/swagger
- Health check: http://localhost:5173/health

O banco SQLite (`chamados.db`) é criado na primeira execução com 24 chamados. Apague o arquivo para recomeçar.

## Decisões técnicas
- Camadas em um único projeto: Controllers (HTTP), Services (regras), Data (EF Core), DTOs, Models e Errors.
- A tela (HTML, CSS e JavaScript puros) é servida pela própria API: um só comando e sem CORS.
- Erros em ProblemDetails:
  - 400: entrada inválida.
  - 404: chamado não encontrado.
  - 409: ação em conflito com o estado atual (chamado Fechado, transição inválida, exclusão de não Aberto).
  - 422: dados bem formados que violam regra de negócio (Crítica sem descrição de 20 caracteres).
- Datas gravadas em UTC e exibidas no fuso do navegador.
- Migrations do EF Core em `api/Data/Migrations`.

## Extras
- Testes: `dotnet test tests/Api.Tests`
- Docker: `docker compose up --build` e abra http://localhost:5173
- Ordenação: clique no cabeçalho das colunas.
- Busca sem diferenciar acentos.
- Concorrência: envie `versao` no PUT ou PATCH; se estiver desatualizada, a API responde 409.
- JWT (desligado por padrão): defina `Auth__Habilitado=true` e `Auth__Senha`; o usuário é `admin`. A chave é gerada a cada inicialização.
- Telas extras: Painel, Equipamentos (dados fixos), Usuários, Relatórios e Configurações.

## O que eu melhoraria
Usuários persistidos com senha em hash, testes de integração dos endpoints e cadastro de equipamentos.

## Uso de IA
A primeira versão da API, da tela e deste README foi gerada com o Claude (Anthropic).
[Descreva aqui o que você testou, revisou e alterou.]
