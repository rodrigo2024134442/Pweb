# Sessão 04: Gestão, secções 2 a 5

| | |
|---|---|
| **Data** | 2026-12-12 |
| **Quem** | Marco, com o Claude |
| **Passos do guia no fim da sessão** | Gestão: secções 1 a 5 feitas e verificadas. A seguir: **6.0 / 6.1** (Categorias) |

---

## 1. Organização dos guias

| Guia | Fichas |
|---|---|
| Gestão (`MyHotels_Gestao_Guia.html`) | 3, 4 e 5 (a ficha 2 é introdução) |
| API (`MyHotels_API_Guia.html`) | 6, mais a parte da API da ficha 8 B (JWT, roles) |
| Frontend (`MyHotels_Frontend_Guia.html`) | 7, mais a ficha 8 (partes A e B; a C ainda não saiu) |

A ficha 7 é do frontend (FrutiLândia), não da API. A ficha 8 também mexe na Gestão de Loja (A.7 tabelas novas, A.9 aprovação de funcionários, C encomendas), mas o guia da Gestão já tem o equivalente: login só para contas ativas (5.f), página de utilizadores (8), reservas e pagamentos (7). Favoritos e IVA não são pedidos pelo enunciado; o carrinho decide-se no guia do frontend.

## 2. Decisões

| Decisão | Porquê |
|---|---|
| **O NIF fica no `ApplicationUser`** (Marco) | Já estava no código desde o 2.3, como na ficha 5; a ficha 8 também o mantém na tabela de utilizadores; o enunciado pede dados de registo próprios do cliente |

## 3. O que foi feito

| Passo | Quem | Notas |
|---|---|---|
| 2.2, 2.3 (V2) | Claude | Apagado `ModoDisponibilizacao.cs`; `Alojamento.cs`, `ReservaItem.cs` e `ApplicationDbContext.cs` iguais ao guia |
| 3.a | Marco | `AppConfig.cs` |
| 3.b, 3.c, 3.d | Claude | 5 interfaces, 5 serviços, `Inicializacao.cs`, `Program.cs` (UTF-8 com assinatura) |
| 4.a, 4.b | Marco | Migration `20261212161654_BDInicial`; base de dados `MyHotelsPWeb` |
| 5.a, 5.c, 5.e, 5.f | Marco | `Routes.razor`, `_Imports.razor`, `Home.razor`, `Sobre.razor`, os 2 excertos do `Login.razor` |
| 5.b, 5.d | Claude | `Aviso`, `Confirmacao`; `MainLayout`, `TopBar`, `NavMenu` com os `.razor.css` |

## 4. Como foi verificado

- Os 38 ficheiros completos das secções 1 a 5 e os 2 excertos do login foram comparados com o código do guia: iguais.
- Compila com 0 erros e 0 avisos.
- Base de dados: 15 tabelas, as 3 restrições `CK_Alojamentos_*`; 5 hotéis, 23 alojamentos (todos com imagem), 9 reservas, 10 linhas, 9 pagamentos, 6 utilizadores, 3 perfis; primeiro alojamento a 114,00 € com 12 unidades.
- Não testado pelo Claude no browser: o "Verificar" do 5.f (`cliente3` recusado, `funcionario` entra com o menu de três grupos).

## 5. Lembretes

- **Só uma pessoa cria migrations.** O colega, ao fazer pull, corre só `Update-Database`.
- [ ] Contar ao colega as decisões da V2, as duas soluções e a organização dos guias (secção 1).
- [ ] Reler o porquê de cada entidade.
- [ ] Mais tarde: acrescentar a ficha 8 aos guias da API (JWT) e do frontend.
