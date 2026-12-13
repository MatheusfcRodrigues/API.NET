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
- `EnsureCreated` em vez de migrations, por simplicidade.

## O que ficou de fora
Testes unitários, Docker, ordenação por colunas, JWT e as demais telas. O botão "Novo chamado" é apenas visual.

## O que eu melhoraria
Testes com xUnit das regras, migrations, controle de concorrência e busca que ignore acentos (hoje "patricia" não encontra "Patrícia").

## Uso de IA
A primeira versão da API, da tela e deste README foi gerada com o Claude (Anthropic).
[Descreva aqui o que você testou, revisou e alterou.]
