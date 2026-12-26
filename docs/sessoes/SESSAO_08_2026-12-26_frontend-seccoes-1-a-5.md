# Sessão 08: frontend, secções 1 a 5 (2026-12-26)

| | |
|---|---|
| **Quem** | Marco, com o Claude |
| **Passos do guia no fim da sessão** | Frontend: secções 1 a 5 feitas. A seguir, Rodrigo: secções 6 a 10 |

## 1. O que foi feito

Os seis projetos do frontend entraram na solução `MyHotelsAPI`, ao lado da `RESTfulAPI` do Rodrigo, com o código do guia do frontend (secções 1 a 5): `MyHotelsMAUI`, `MyHotelsBlazor`, `RCLAPI`, `RCLComum`, `RCLAlojamentos` e `RCLReservas`, já com o logótipo e as páginas provisórias.

Única mudança em relação ao guia: no `RCLAPI/AppConfig.cs`, a porta da API é a `7046` (a do `launchSettings.json` da API do Rodrigo, que vai no Git), em vez da `7160` do guia.

## 2. Como foi verificado

- A solução inteira compila com 0 erros e 0 avisos (o MAUI para Windows e Android).
- Com a API a correr contra a `MyHotelsPWeb` (só leituras): a Home da Web tem estilos e o logótipo, o teste da API diz "200 OK em https://localhost:7046/api/hoteis", e Alojamentos e Reservas abrem as páginas provisórias, também com F5.
- Não foi aberta a janela do MAUI (Windows ou emulador Android).

## 3. Lembretes

- [ ] Marco: rever e fazer commit e push, para o Rodrigo começar a secção 6.
- [ ] Abrir o MAUI em Windows Machine (passo 5.b) uma vez no Visual Studio.
