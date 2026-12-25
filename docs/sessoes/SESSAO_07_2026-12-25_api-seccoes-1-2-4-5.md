# Sessão 07: API, secções 1, 2, 4 e 5 (2026-12-25)

| | |
|---|---|
| **Data** | 2026-12-25 |
| **Quem** | Rodrigo, com o Claude |
| **Passos do guia no fim da sessão** | API: secções 1, 2, 4 e 5 feitas e testadas (os 60 pedidos dos roteiros). Falta o Dev Tunnel (3.b) e o Postman (3.c) |

> **Entrega: 28 de dezembro de 2026** (enunciado V2, ponto 12). O enunciado não diz a hora: não deixar para a noite.

## 1. O que foi feito

Solução nova `MyHotelsAPI`, na pasta `MyHotelsAPI` do repositório, com o projeto `RESTfulAPI` (template de API Web, .NET 8, com controllers). O código é o do guia da API, ficheiro a ficheiro:

| Secção do guia | O que entrou |
|---|---|
| 1 e 2 | Entidades, contexto e verificação da base de dados, DTOs, Mappers, Repositories, erros, Services, `Program.cs`, controllers de Hotéis, Categorias e Alojamentos |
| 4 | Contas e login com JWT: pasta `Autenticacao`, `TokenService`, `AuthService`, `AuthController`, `[Authorize]` nos 9 POST/PUT/DELETE do catálogo |
| 5 | Reservas do cliente e pagamento simulado: `ReservaService`, `ReservasController`, DTOs e Mapper |

A API arranca em `https://localhost:7046` (porta do `launchSettings.json`, que vai no Git). É a porta que o frontend usa no `AppConfig` (passo 4.e do guia do frontend), quando não se usa o túnel.

Não há migration nova: a API usa a base de dados `MyHotelsPWeb` criada pela Gestão. As entidades e o `AppDbContext` foram comparados com os da Gestão: iguais, só sem o `ValidaMorada` no `Hotel`, como diz o guia.

## 2. Problema encontrado

Na primeira cópia faltou o `ReservasController.cs` (erro na cópia, não no guia): o `/api/reservas` dava 404. Foi acrescentado e a API reiniciada.

## 3. Como foi verificado

No PC do Rodrigo, com a `MyHotelsPWeb` e os dados de exemplo da Gestão:

- Compila com 0 erros e 0 avisos; a consola diz que a base de dados foi verificada e abre o Swagger.
- Os 60 pedidos dos roteiros do guia dão o esperado: 3.a (catálogo, 1 a 34), 4.h (contas, 35 a 48) e 5.e (reservas, 49 a 60). Os pedidos foram feitos a partir da página do Swagger, com `fetch`; o 34 (PATCH) também, em vez do Postman.
- Os registos criados nos pedidos 16 a 31 e 47 foram apagados no fim.

Dados de teste que ficaram na base de dados (como o guia prevê):

- a conta `ana@exemplo.pt`, Pendente (pedido 35);
- a reserva 10 do `cliente1`, paga e Pendente (pedidos 50 e 57). Na Gestão deve aparecer como Pendente, já paga.

Não testado: o Dev Tunnel e o Postman.

## 4. Enunciado V2, relido

O que os guias não fazem e fica para o grupo:

- **Relatório (15% da nota):** além das regras de negócio, tem de ter as credenciais, o objetivo e se foi alcançado, a completude, as dificuldades e como foram superadas, e uma análise autocrítica.
- **MER:** entregável obrigatório (há um na secção 2.1 do guia da Gestão).
- **PDF:** nomes, números, ramos e cursos dos dois alunos, juntos, e as credenciais dos utilizadores de exemplo.
- A **defesa vale 35%** (explicar código e fazer pequenas alterações) e a qualidade do código 40%.
- O ponto 1 do enunciado ainda fala em "modos de disponibilização" (resto da V1). Saíram porque o ponto 8.B já não os pede (sessão 03); a disponibilização é o estado do alojamento (RN15). Saber explicar na defesa.

## 5. Lembretes

- [ ] Rodrigo: Dev Tunnel da API (3.b); o Postman (3.c) é opcional.
- [ ] Combinar com o Marco a divisão proposta pelo Rodrigo: Rodrigo fica com a API, o frontend das secções 6 a 10, o relatório e o PDF; o Marco com o frontend das secções 1 a 5 e 11, os testes da Gestão (secção 10), a base de dados e o ZIP.
- [ ] Commit desta sessão: a pasta `MyHotelsAPI`, o progresso e este ficheiro.
