# Sessão 06: guias da API e do frontend com a ficha 8 (2026-12-20)

> Só mudaram os guias. Nenhum código do projeto foi alterado nesta parte.

## 1. O que entrou

| Guia | Secções novas |
|---|---|
| API | 4: registar, entrar, renovar e sair (JWT), catálogo protegido. 5: reservas do cliente e pagamento simulado |
| Frontend | 6 a 12: Home das figuras, alojamento, favoritos, carrinho, criar conta, entrar, reservar, pagar, histórico; sessão na Web e no MAUI |

As secções das fichas 6 e 7 mantêm-se e continuam a ser o ponto de partida.

## 2. Diferente da ficha 8

- A conta criada fica Pendente até a Gestão a aprovar; a app do cliente recusa Admin e Funcionário.
- Reservas em vez de encomendas: um só hotel, datas e hóspedes.
- Carrinho e favoritos ficam só no dispositivo: não há tabelas nem migration novas.
- Ficaram de fora, porque o enunciado não os pede: perfil, filtros do histórico, histórico de ações, cancelamento pelo cliente.

## 3. Como foi verificado

Numa cópia fora do projeto e numa base de dados de teste, já apagada:

- O código foi extraído dos dois guias e compilado por fases, pela ordem dos passos: 0 erros e 0 avisos (API, Web, MAUI Windows). O MAUI também compila para Android.
- API: contas, tokens alterados, permissões, reservas, e 5 pagamentos ao mesmo tempo (só um passa).
- Web, no browser: filtros, favoritos, carrinho, criar conta, entrar, reservar, pagar, histórico, sair, renovação do token e API parada; tamanhos de PC e telemóvel.
- Não testado: a app MAUI a correr (só compilada), o Dev Tunnel, e pagar no mesmo instante em que a Gestão rejeita a reserva.

## 4. Lembretes

- [x] As páginas e correções da sessão 05 ficam no projeto da Gestão (Marco).
- [ ] Marco: rever a secção 9 e fazer a secção 10 do guia da Gestão.
- [ ] Comparar a Home com as figuras do enunciado antes da entrega.
