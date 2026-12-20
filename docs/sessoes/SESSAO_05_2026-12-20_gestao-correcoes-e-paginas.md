# Sessão 05: Gestão, correções e páginas (secções 6 a 8)

| | |
|---|---|
| **Data** | 2026-12-20 |
| **Quem** | Marco, com o Claude |
| **Passos do guia no fim da sessão** | Gestão: secções 1 a 8 feitas e testadas. Falta o percurso da secção 10 feito pelo grupo e levar as regras (secção 9) para o relatório |

> **Entrega: 28 de dezembro de 2026** (enunciado V2, ponto 12). Não são aceites trabalhos depois.

## 1. O que chegou de novo

A ficha 8 ficou completa: parte C (encomendas) e uma versão revista do enunciado das aulas. No nosso tema, encomendas são reservas. Na Gestão, o que a C traz de útil são as transações e a concorrência. O histórico de ações (`AcoesEncomenda`) ficou de fora: o enunciado não o pede.

## 2. Correções (no projeto e no guia)

| Problema | Correção | Ficheiros |
|---|---|---|
| Um cliente ativo conseguia entrar na Gestão; o enunciado diz que os clientes não têm acesso | O login só aceita os perfis Admin e Funcionario | `Login.razor` |
| O login dizia o estado da conta mesmo com a palavra-passe errada | O motivo só aparece a quem acerta na palavra-passe | `Login.razor` |
| Quem se registava ficava logo com a sessão iniciada, mesmo Pendente | O registo volta ao login com uma mensagem | `Register.razor` |
| As mensagens "Erro: ..." apareciam a verde | Passa a reconhecer "Erro" além de "Error" | `StatusMessage.razor` |
| Duas confirmações ao mesmo tempo vendiam a mesma unidade; cancelar e pagar ao mesmo tempo deixava paga uma reserva cancelada | Transação e bloqueio da linha do hotel (`BloqueiaHotelAsync`) | `ReservasService.cs`, `PagamentosService.cs` |

Não há migration nova.

## 3. Páginas criadas (Claude, a partir do guia)

21 ficheiros: Categorias, Hotéis, Alojamentos (com Preços e stocks e Só listagem), Reservas, Pagamentos e Utilizadores.

Nomes do CRUD mudados a pedido do Marco (Categorias, Hotéis e Alojamentos): `Details` passa a `Read` e `Edit` a `Update`, nos ficheiros e nos endereços. O `Details` das Reservas (7.b) mantém-se: não é um CRUD.

## 4. Como foi verificado

Numa base de dados de teste à parte, apagada no fim (a `MyHotelsPWeb` não foi alterada):

- Compila com 0 erros e 0 avisos; os 58 ficheiros completos do guia são iguais aos do projeto.
- Concorrência, 40 pares de confirmações simultâneas para uma só unidade: o código antigo vendeu a mais nos 40; o novo, em nenhum. Canceladas mas pagas: 36 antes, 0 depois.
- Login e registo: administrador e funcionário entram; `cliente1`, `cliente3`, `cliente4`, palavra-passe errada e conta acabada de registar são recusados.
- As 23 páginas abrem sem erros. Testados: categoria vazia, repetida e nova; hotel sem cidade, com código postal errado e válido; hotel com alojamentos não se apaga; preço e unidades; reservas 8, 7, 3 e 1 (secção 7 do guia); ativar utilizadores e dar o perfil Funcionário.
- Não testado desta vez: editar registos, criar alojamentos, filtros, ordenação e envio de imagens.

## 5. Lembretes

- [ ] Fazer o percurso da secção 10 e reler os "Porquê" (defesa).
- [ ] Combinar com o colega quem faz a API, o frontend e o relatório.
- [x] (sessão 06) Acrescentar a ficha 8 aos guias: JWT e reservas na API; aspeto das figuras, login, reserva, pagamento e histórico no frontend.
