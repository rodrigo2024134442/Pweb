# Sessão 09: frontend, secções 6 a 10 (2026-12-27)

| | |
|---|---|
| **Data** | 2026-12-26 à noite e 2026-12-27 |
| **Quem** | Rodrigo, com o Claude |
| **Passos do guia no fim da sessão** | Frontend: secções 6 a 10 feitas; a app Web compila, arranca e passa o roteiro do cliente (secção 12). Falta a secção 11 (MAUI), do Marco |

> **Entrega: 28 de dezembro de 2026** (enunciado V2, ponto 12). O enunciado não diz a hora: não deixar para a noite.

## 1. O que foi feito

Partiu do commit `de7352e` do Marco (secções 1 a 5). Antes de mexer, os 18 ficheiros desse commit foram comparados com o guia: iguais, tirando a porta da API no `RCLAPI/AppConfig.cs` (7160 → 7046, de propósito) e uma linha em branco no `RCLAPI.csproj`.

| Secção do guia | O que entrou |
|---|---|
| 6 | Apagado o provisório (6.c, apagado à mão pelo Rodrigo); pacotes; ícones; `app.css` |
| 7 | `RCLAPI`: DTOs, serviços da API, favoritos, carrinho e sessão |
| 8 | `RCLComum`: componentes, barra de topo, página Registar |
| 9 | `RCLAlojamentos` (Home, Alojamento, Favoritos) e `RCLReservas` (Carrinho, NovaReserva, MinhasReservas, DetalheReserva) |
| 10 | App Web (`MyHotelsBlazor`): sessão com cookie, página Entrar, `Program.cs` |

No total entraram 120 ficheiros. Doze deles substituíram ficheiros do commit do Marco, como o guia manda (`App.razor`, `MainLayout.razor`, `Routes.razor`, `_Imports.razor` e `Program.cs` da app Web; `RCLAPI.csproj`, `RCLComum.csproj`, `RCLComum/wwwroot/app.css` e os `_Imports.razor` das quatro RCL). Antes de cada substituição confirmou-se que o ficheiro no PC era o do commit.

Ficheiros apagados no 6.c: `Pages/Home.razor` e `MainLayout.razor.css` das duas apps, `wwwroot/images/myhotels.png` das duas apps, `RCLAPI/EstadoApi.razor`, `RCLComum/Shared/NavMenu.razor` (e o `.css`), `AlojamentosComponent.razor` e `ReservasComponent.razor`.

## 2. Problema encontrado

O guia tira os ícones do `Ficha8_Recursos.zip`, que não temos. Os 18 ícones (aviso, carrinho, coracao, coracao-cheio, entrar, erro, fechar, info, lixo, localizacao, lupa, mais, menos, registar, sair, seta-direita, seta-esquerda, sucesso) foram desenhados de novo em SVG, com os nomes que o código usa. O `reservas.svg` e o `sem-imagem.svg` são os do guia. Se o zip aparecer, basta trocar os ficheiros.

O MAUI ainda não compila: precisa da secção 11 (sessão no SecureStorage, Entrar, `MauiProgram.cs`), que é do Marco.

## 3. Como foi verificado

No PC do Rodrigo, com a API (7046), a Gestão (7128) e a app Web (7057) a correr:

- Compilação: 5 projetos bem-sucedidos, 0 com falha (sem o MAUI).
- Roteiro do cliente (secção 12 do guia): os 18 passos dão o esperado, entre eles filtros, favoritos que ficam depois de recarregar, carrinho com 2 Suites Júnior, aviso de um só hotel, aviso de capacidade (9 para 6), erro de data passada, 1 575,00 € por 3 noites, recusa do funcionário, mensagem de conta pendente, reserva criada como Pendente e carrinho vazio, pagamento MB Way simulado, reserva de outro cliente com "Não encontrámos esta reserva.", volta ao sítio certo depois do login e registo com conta Pendente.
- Passo 13: a reserva 11, confirmada na Gestão pelo funcionário, aparece como Confirmada na app.
- Passo 15 (token renovado depois de 6 minutos): passou: depois de 6 minutos com sessão aberta (o token de acesso dura 5), a lista de reservas abriu sem pedir login, logo o token foi renovado com o refresh token.
- Passo 18 (API parada): passou: com a API fechada, a Home mostra "Não foi possível contactar o MyHotels. Verifica a ligação à internet." e o botão "Tentar outra vez" (demora uns segundos, enquanto a ligação falha).
- A Home, à vista, bate com as figuras do enunciado (barra azul, cartões azuis com a lupa). Falta ver em ecrã de telemóvel.

Dados de teste que ficaram na base de dados:

- a reserva 11 do `cliente1`, paga e Confirmada (passos 11 a 13);
- a conta `teste.frontend@exemplo.pt`, Pendente (passo 17);
- os da sessão 07: a reserva 10 do `cliente1` e a conta `ana@exemplo.pt`.

## 4. Próximos passos

- Marco: secção 11 do frontend (MAUI) e correr o roteiro no Windows.
- Rodrigo: Dev Tunnel da API (3.b), para o MAUI em Android.
- Relatório: passar as partes do frontend de "em desenvolvimento" para feito.
