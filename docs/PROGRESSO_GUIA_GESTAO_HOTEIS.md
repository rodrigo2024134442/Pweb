# Progresso dos guias: Gestão de Hotéis, RESTfulAPI e Frontend

Lista de todos os passos dos três guias da pasta `docs`, para o grupo saber, a qualquer momento, em que passo está o projeto e quem está a fazer o quê:

| Guia | Aplicação | Pré-requisito |
|---|---|---|
| `MyHotels_Gestao_Guia.html` | Gestão de Hotéis (backoffice), solução `MyHotelsGestao` | nenhum |
| `MyHotels_API_Guia.html` | RESTfulAPI (ficha 6 e parte API da ficha 8), solução `MyHotelsAPI` | Gestão até à secção 4 (base de dados criada e com dados) |
| `MyHotels_Frontend_Guia.html` | Frontend: MAUI + Web + 4 RCL (fichas 7 e 8), solução `MyHotelsFrontend` | API até à 2.l para as secções 1 a 5; API completa para as 6 a 12 |

Todos seguem a **versão 2 do enunciado** (sessão 03): o que a V2 deixou de pedir saiu do trabalho (modos de disponibilização, preço base + percentagem). O logótipo está em `docs/logo`.

---

## Onde estamos

| | |
|---|---|
| **Passo atual** | **Tudo feito e testado**: Gestão, API e frontend (Web e MAUI). O roteiro do cliente (frontend, secção 12.a) passou na Web (Rodrigo), em Windows, no emulador Android e num emulador de tablet (Marco), estes dois pelo Dev Tunnel. Entrega: **28 de dezembro de 2026** |
| **Próximo passo** | Marco: commit e push das correções dos testes; copiar o `.mdf`/`.ldf`; montar o ZIP e confirmar que compila depois de descompactado. Rodrigo: fechar o relatório (falta a parte do MAUI, com o resultado dos testes) e o PDF |
| **Última atualização** | 2026-12-27 (testes do MAUI e correções; sessão 10, secção 9) |
| **Base de dados** | `MyHotelsPWeb` (SQL Server LocalDB), com os dados de exemplo e os dados criados nos testes. **Decidido a 2026-12-27 (Marco): vai assim no ZIP, sem recriar** |
| **Projeto criado para** | SQL Server LocalDB (a pasta `Data/Migrations` do template fica) |

> Atualizar esta caixa sempre que um passo muda de estado.

### 🔔 Lembretes em aberto

- [ ] **Marco:** rever a secção **9** do guia da Gestão (`MyHotels_Gestao_Guia.html`), mais para o final do trabalho.
- [ ] **Marco:** fazer a secção **10** do guia da Gestão, mais para o final do trabalho (antes da entrega, 28 de dezembro).
- [x] As páginas e correções da sessão 05 ficam no projeto da Gestão (decidido a 2026-12-20, Marco).
- [x] O **NIF** fica no `ApplicationUser` (decidido a 2026-12-12, Marco): já está no código desde o 2.3, como na ficha 5, e a ficha 8 também o mantém na tabela de utilizadores.
- [x] **Visual novo** (2026-12-27, Marco): logótipo preto e dourado com 5 estrelas; tema preto, dourado e marfim nas apps (Web e MAUI) e na Gestão; fotografias do Pexels nos dados de exemplo (`img/seed/*.jpg`). A disposição das figuras do enunciado não mudou. **A base de dados `MyHotelsPWeb` tem de ser recriada** para ter as fotografias (ver a sessão 10). Créditos das fotografias para o relatório: sessão 10.
- [x] **Três soluções** (2026-12-27, Marco): `MyHotelsGestao` (Gestão; era `MyHotels.sln`), `MyHotelsAPI` (só a API) e `MyHotelsFrontend` (MAUI, Web e as 4 RCL, na pasta `MyHotelsFrontend`). O enunciado não diz quantas soluções; fala em três aplicações. Guias atualizados. Mais uma quarta, `MyHotels.sln` na raiz, com os 8 projetos, para abrir e correr tudo numa só janela. **Rodrigo: fazer `git pull` antes de mexer no frontend e abrir as soluções pelos nomes novos.**
- [x] Decisões da **versão 2 do enunciado** (2026-11-25, Marco): sai o que a V2 não pede (modos de disponibilização, preço base + percentagem); a API segue a ficha 6 (CRUD); duas soluções (`MyHotels` e `MyHotelsAPI`, com o frontend). Ver a sessão 03.
- [ ] Contar ao colega as decisões da V2 e a nova organização em duas soluções.
- [x] Divisão do resto do trabalho proposta pelo Rodrigo (2026-12-25), **aceite pelo Marco a 2026-12-26**: Rodrigo fica com a API, o frontend das secções 6 a 10, o relatório e o PDF; o Marco com o frontend das secções 1 a 5 e 11, os testes da Gestão (secção 10), a base de dados e o ZIP.
- [ ] A API arranca em `https://localhost:7046` (porta do `launchSettings.json`, que vai no Git): é a que o frontend usa no `AppConfig` (passo 4.e), ou o endereço do túnel.
- [x] **ZIP** (Marco, 2026-12-27): `MarcoMarcelo2024114817_RodrigoCosta2024134442_TP20262027.zip` em `Desktop\PWEB\TP`, feito com `git archive` (sem `bin`, `obj`, `.vs` e `Chaves`) e com a BD em `MyHotels/BaseDados`. Descompactado, as 4 soluções compilam com 0 erros e 0 avisos (o Android só num caminho curto, erro APT2098). **Falta juntar o relatório e o PDF.**
- [ ] **Moodle** com erro de base de dados (2026-12-27): se continuar, tirar print com a hora visível.
- [x] **Dev Tunnel novo** (2026-12-27, Marco): persistente e **público**, da conta do Marco; o endereço está no `AppConfig.ApiUrlTunel`. Cada um usa o seu túnel (ver a sessão 10, secção 9).
- [ ] **Reler o porquê de cada entidade** (guia: secção 2.1 e blocos "Porquê" das secções 2.2 e 2.3), a pensar na defesa.

> Quando um lembrete estiver resolvido, marcar `[x]` e escrever a decisão no registo da sessão em que foi tomada.

---

## Como usar este ficheiro

1. Antes de começar um passo, puxar as alterações do colega (`git pull`) e ver aqui se alguém já o tem **Em curso**.
2. Pôr o passo **Em curso**, com o nome de quem o faz, e fazer commit só deste ficheiro (assim o colega vê logo).
3. Fazer o passo seguindo o guia, até ao bloco **Verificar** desse passo.
4. Pôr o passo **Feito**, com a data, e fazer commit com a mensagem `Passo X.y: <descrição>` (por exemplo `Passo 2.2: entidades`).
5. Quando o Claude rever o passo, marcar **Revisto** e escrever na coluna Notas o que foi corrigido.

### Estados

| Símbolo | Estado | Significado |
|---|---|---|
| ⬜ | Por fazer | Ninguém começou |
| 🟡 | Em curso | Alguém está a fazer (ver coluna Quem) |
| ✅ | Feito | Feito e verificado pelo bloco "Verificar" do guia |
| 🔍 | Revisto | Feito e revisto pelo Claude |
| ⚠️ | Com problemas | Feito mas não compila ou não passa no "Verificar"; ver Notas |

---

## Regras para trabalhar a dois

Resumo da ficha 5, secção E.11, aplicado a este projeto:

- **Um passo de cada vez por pessoa.** Dois passos que mexem no mesmo ficheiro (por exemplo o `Program.cs` ou o `ApplicationDbContext.cs`) nunca ficam **Em curso** ao mesmo tempo.
- **Migrations: só uma pessoa as cria.** A migration `BDInicial` (passo 4.a) é criada por uma pessoa e vai para o Git. O colega faz `git pull` e corre só `Update-Database`; nunca cria a mesma migration outra vez.
- **A base de dados não vai para o Git.** Cada um tem a sua `MyHotelsPWeb` no seu LocalDB, recriada com `Update-Database` + F5 (os dados de exemplo são criados pela `Inicializacao`).
- **Nunca alterar uma migration que já foi para o Git.** Para corrigir, cria-se uma migration nova.
- **Versões iguais.** O mesmo Visual Studio 2022, o mesmo SDK .NET 8 e os pacotes NuGet todos na versão **8.0.31**. Ninguém atualiza pacotes sozinho.
- **Pasta curta, fora do OneDrive.** Caminhos muito longos dão erro no SQL Server ("O nome de ficheiro ou a extensão é demasiado longo").

---

## Passos do guia

### Secção 0: Antes de começar (leitura)

| Passo | O que se faz | Estado | Quem | Data | Notas |
|---|---|---|---|---|---|
| 0.1 a 0.5 | Ler: o que se vai construir, decisões sobre o enunciado, ponto de partida | ✅ | Marco | 2026-10-25 | |

### Secção 1: Criar o projeto

| Passo | O que se faz | Ficheiros | Estado | Quem | Data | Notas |
|---|---|---|---|---|---|---|
| 1.a | Solução `MyHotels` + projeto `GestaoHoteis` (Aplicativo Web Blazor, .NET 8, Contas Individuais, Servidor, Global) | `MyHotels.sln` (hoje `MyHotelsGestao.sln`), `GestaoHoteis.csproj` | ✅ | Marco | 2026-10-25 | Criado para LocalDB |
| 1.b | Apagar `Counter`, `Weather`, `Error` e `Auth` | `Components/Pages/` | ✅ | Marco | 2026-10-25 | Só ficou `Home.razor` |
| 1.c | Instalar a QuickGrid (`Microsoft.AspNetCore.Components.QuickGrid.EntityFrameworkAdapter` 8.0.31); connection string `Database=MyHotelsPWeb` | `GestaoHoteis.csproj`, `appsettings.json` | ✅ | Marco | 2026-10-26 | QuickGrid 8.0.31 instalada |
| 1.d | Ícones em `wwwroot/img`; imagens de exemplo em `wwwroot/img/seed`; logótipo | `wwwroot/img/`, `wwwroot/img/seed/`, `wwwroot/favicon.png` | ✅ | Claude | 2026-11-25 | 7 ícones + 11 imagens (2026-10-26); logótipo (`logo-myhotels.png`, `logo-myhotels-branco.png`) e `favicon.png` novo (2026-11-25), do mesmo canvas |

### Secção 2: Modelo de dados

| Passo | O que se faz | Ficheiros | Estado | Quem | Data | Notas |
|---|---|---|---|---|---|---|
| 2.1 | Ler o MER e a tabela das relações (entregável do enunciado) | (nenhum) | ✅ | Marco | 2026-10-26 | |
| 2.2 | Pasta `Entities` com as 8 entidades | `Entities/Estados.cs`, `Morada.cs`, `Hotel.cs`, `Categoria.cs`, `Alojamento.cs`, `Reserva.cs`, `ReservaItem.cs`, `Pagamento.cs` | 🔍 | Marco | 2026-10-26 | Revisto em 2026-10-26. **V2** aplicada pelo Claude a 2026-12-12: `ModoDisponibilizacao.cs` apagado; `Alojamento.cs` (um só `Preco`) e `ReservaItem.cs` iguais ao guia; compila 0/0 |
| 2.3 | Utilizador, perfis e contexto | `Data/ApplicationUser.cs`, `Data/Perfis.cs` (novo), `Data/ApplicationDbContext.cs` | 🔍 | Marco | 2026-10-26 | Revisto em 2026-10-26. **V2** aplicada pelo Claude a 2026-12-12: `ApplicationDbContext.cs` igual ao guia (sem modos, sem coluna calculada); compila 0/0 |

### Secção 3: Serviços, dados iniciais e arranque

| Passo | O que se faz | Ficheiros | Estado | Quem | Data | Notas |
|---|---|---|---|---|---|---|
| 3.a | `AppConfig` | `AppConfig.cs` | 🔍 | Marco | 2026-12-12 | Igual ao guia |
| 3.b | Serviços: 5 interfaces + 5 classes | `Interfaces/I*Service.cs`, `Services/*Service.cs` (Imagens, Mensagens, Reservas, Pagamentos, Utilizadores) | ✅ | Claude | 2026-12-12 | Copiados do guia a pedido do Marco. 2026-12-20: transações e bloqueio por hotel em Reservas e Pagamentos (sessão 05) |
| 3.c | Dados iniciais e de demonstração | `Data/Inicializacao.cs` | ✅ | Claude | 2026-12-12 | Copiado do guia a pedido do Marco |
| 3.d | `Program.cs` completo (gravar em UTF-8) | `Program.cs` | ✅ | Claude | 2026-12-12 | Copiado do guia (UTF-8 com assinatura); compila com 0 erros e 0 avisos |

### Secção 4: Base de dados

| Passo | O que se faz | Ficheiros | Estado | Quem | Data | Notas |
|---|---|---|---|---|---|---|
| 4.a | `Add-Migration BDInicial` + `Update-Database` | `Data/Migrations/<data>_BDInicial.cs` | 🔍 | Marco | 2026-12-12 | `20261212161654_BDInicial`. **Só uma pessoa** cria a migration. Verificado: 15 tabelas, as 3 restrições `CK_Alojamentos_*` |
| 4.b | Primeiro arranque (F5): dados de exemplo | (base de dados) | 🔍 | Marco | 2026-12-12 | Verificado: 5 hotéis, 23 alojamentos (todos com imagem), 9 reservas, 10 linhas, 9 pagamentos, 6 utilizadores, 3 perfis; 1.º alojamento 114.00 € e 12 unidades |

### Secção 5: Layout, menu e componentes partilhados

| Passo | O que se faz | Ficheiros | Estado | Quem | Data | Notas |
|---|---|---|---|---|---|---|
| 5.a | `Routes.razor` (Acesso negado vs. login) | `Components/Routes.razor` | 🔍 | Marco | 2026-12-12 | Igual ao guia |
| 5.b | Componentes partilhados | `Components/Shared/Aviso.razor`, `Confirmacao.razor` | ✅ | Claude | 2026-12-12 | Copiados do guia |
| 5.c | `_Imports.razor` | `Components/_Imports.razor` | 🔍 | Marco | 2026-12-12 | Igual ao guia |
| 5.d | Layout: MainLayout, TopBar (novo) e NavMenu, com os `.razor.css` | `Components/Layout/*` | ✅ | Claude | 2026-12-12 | Copiados do guia (6 ficheiros); compila com 0 erros e 0 avisos. Limpar e recompilar a solução depois de mexer em CSS |
| 5.e | Painel (Home) e Sobre | `Components/Pages/Home.razor`, `Sobre.razor` | 🔍 | Marco | 2026-12-12 | Iguais ao guia |
| 5.f | Login: só entram administradores e funcionários ativos; o registo não inicia sessão | `Login.razor`, `Register.razor`, `StatusMessage.razor` | ✅ | Claude | 2026-12-20 | Corrigido e testado (sessão 05) |

### Secção 6: Páginas CRUD

| Passo | O que se faz | Ficheiros | Estado | Quem | Data | Notas |
|---|---|---|---|---|---|---|
| 6.0 | Ler como se usa o scaffolding (gerar, substituir logo os 5 ficheiros, compilar) | (nenhum) | ✅ | Claude | 2026-12-20 | Depois do 1.º scaffolding, comparar o `Program.cs` com o da secção 3.d |
| 6.1 | Categorias | `Components/Pages/CategoriaPages/` (Index, Create, Read, Update, Delete) | ✅ | Claude | 2026-12-20 | |
| 6.2 | Hotéis | `Components/Pages/HotelPages/` (5 ficheiros) | ✅ | Claude | 2026-12-20 | |
| 6.3 | Alojamentos | `Components/Pages/AlojamentoPages/` (5 ficheiros) | ✅ | Claude | 2026-12-20 | Atenção à ordem em `AplicaFiltros` |
| 6.4 | Preços e stocks | `AlojamentoPages/Precos.razor` | ✅ | Claude | 2026-12-20 | |
| 6.5 | Só listagem | `AlojamentoPages/Listagens.razor` | ✅ | Claude | 2026-12-20 | |

### Secção 7: Reservas e pagamentos

| Passo | O que se faz | Ficheiros | Estado | Quem | Data | Notas |
|---|---|---|---|---|---|---|
| 7.a | Listagem de reservas | `Components/Pages/ReservaPages/Index.razor` | ✅ | Claude | 2026-12-20 | |
| 7.b | Detalhe e decisões sobre uma reserva | `Components/Pages/ReservaPages/Details.razor` | ✅ | Claude | 2026-12-20 | Verificar: reservas 8, 7, 1 e 3 (secção 7 do guia) |
| 7.c | Pagamentos | `Components/Pages/PagamentoPages/Index.razor` | ✅ | Claude | 2026-12-20 | Um pagamento por reserva |

### Secção 8: Utilizadores e perfis

| Passo | O que se faz | Ficheiros | Estado | Quem | Data | Notas |
|---|---|---|---|---|---|---|
| 8 | Gestão de utilizadores | `Components/Pages/UtilizadorPages/Index.razor` | ✅ | Claude | 2026-12-20 | Testar como funcionário e como administrador |

### Secções 9 a 11: Relatório, testes e entrega

| Passo | O que se faz | Estado | Quem | Data | Notas |
|---|---|---|---|---|---|
| 9 | Copiar as regras de negócio (RN01 a RN26) para o relatório | ⬜ | | | |
| 10 | Fazer o percurso de testes completo e preencher a tabela de credenciais do PDF | ⬜ | | | |
| 11 | Lista de verificação, erros frequentes e entregáveis (MER, base de dados, relatório, código, PDF) | ⬜ | | | |

---

## Guia da RESTfulAPI (`MyHotels_API_Guia.html`)

| Passo | O que se faz | Ficheiros | Estado | Quem | Data | Notas |
|---|---|---|---|---|---|---|
| 0 | Ler: arquitetura, endpoints (CRUD da ficha 6 + destaque + disponibilidade), diferenças da ficha 6 | (nenhum) | ✅ | Rodrigo | 2026-12-25 | |
| 1.a | Solução **nova** `MyHotelsAPI` (pasta `MyHotelsAPI` do repositório) com o projeto `RESTfulAPI` (API Web ASP.NET Core, .NET 8, **Usar controles**) | `MyHotelsAPI.sln`, `RESTfulAPI.csproj` | ✅ | Claude | 2026-12-25 | Criada com o template de API Web (.NET 8, com controllers), como no guia. Porta https: 7046 |
| 1.b | Correr e ver o Swagger do template | | ✅ | Claude | 2026-12-25 | O template foi limpo logo a seguir (2.a); o Swagger viu-se com a API completa (2.l) |
| 2.a | Apagar `WeatherForecast*` e `RESTfulAPI.http` | | ✅ | Claude | 2026-12-25 | |
| 2.b | Pastas, pacotes (SqlServer, Identity.EntityFrameworkCore 8.0.31), documentação XML | `RESTfulAPI.csproj` | ✅ | Claude | 2026-12-25 | |
| 2.c | 8 entidades (cópias das da Gestão) | `Entities/*` | ✅ | Claude | 2026-12-25 | Iguais às da Gestão (só sem `ValidaMorada`, como diz o guia) |
| 2.d | `ApplicationUser`, `AppDbContext`, `VerificacaoBaseDados` | `Data/*` | ✅ | Claude | 2026-12-25 | |
| 2.e | 14 DTOs (6 de saída, 8 de entrada) | `DTOs/*` | ✅ | Claude | 2026-12-25 | |
| 2.f | 3 Mappers (ToDto, ToEntity, AplicarEm) | `Mappers/*` | ✅ | Claude | 2026-12-25 | |
| 2.g | 6 Repositories | `Repositories/*` | ✅ | Claude | 2026-12-25 | |
| 2.h | Erros (2) e Services (8, com o `Imagens`) | `Erros/*`, `Services/*` | ✅ | Claude | 2026-12-25 | |
| 2.i | Connection string igual à da Gestão | `appsettings.json` | ✅ | Claude | 2026-12-25 | |
| 2.j | `Program.cs` | `Program.cs` | ✅ | Claude | 2026-12-25 | 6 `AddScoped` |
| 2.k | 4 Controllers | `Controllers/*` | ✅ | Claude | 2026-12-25 | |
| 2.l | Compilar e executar | | ✅ | Rodrigo | 2026-12-25 | Compila com 0 erros e 0 avisos e arranca com a `MyHotelsPWeb` |
| 3.a | Roteiro de testes no Swagger (34 pedidos: leitura, criar, alterar, apagar) | | ✅ | Rodrigo, com o Claude | 2026-12-25 | Os 34 pedidos dão o esperado (o 34, PATCH, feito por fetch e não no Postman); os registos de teste foram apagados |
| 3.b | Dev Tunnel persistente e público | | ✅ | Rodrigo | 2026-12-27 | Túnel `DevTunnelMyHotels` na conta do Rodrigo; o endereço da API está no `ApiUrlTunel` do `AppConfig` do frontend. `GET /api/hoteis` pelo túnel dá os 5 hotéis. Escolher "Nenhum túnel" quando não for preciso |
| 3.c | Coleção do Postman (local e túnel) | | ⬜ | | | |
| 4.a–4.b | Ler como funcionam os tokens; pacote JwtBearer 8.0.31; secção `Jwt` | `RESTfulAPI.csproj`, `appsettings.json` | ✅ | Claude | 2026-12-25 | |
| 4.c | Opções, chaves RSA, claims, perfis, cadeado do Swagger | `Autenticacao/*` (6) | ✅ | Claude | 2026-12-25 | A pasta `Chaves` não vai para o Git (cria o seu `.gitignore`) |
| 4.d–4.e | DTOs e Mapper das contas; `TokenService`, `AuthService` | `DTOs/*`, `ContaMapper`, `Services/*` | ✅ | Claude | 2026-12-25 | |
| 4.f | `Program.cs` com Identity e JWT | `Program.cs` | ✅ | Claude | 2026-12-25 | |
| 4.g | `AuthController`; `[Authorize]` nos 9 POST/PUT/DELETE do catálogo | `Controllers/*` | ✅ | Claude | 2026-12-25 | `[Authorize]` nos 9 POST/PUT/DELETE |
| 4.h | Testes 35 a 48 (contas) | | ✅ | Rodrigo, com o Claude | 2026-12-25 | Os 14 pedidos dão o esperado; ficou a conta de teste `ana@exemplo.pt` (Pendente) |
| 5.a–5.d | Reservas do cliente e pagamento simulado | `ReservaService`, `ReservasController`, DTOs, Mapper | ✅ | Claude | 2026-12-25 | Usa o mesmo bloqueio da Gestão |
| 5.e | Testes 49 a 60 (reservas) | | ✅ | Rodrigo, com o Claude | 2026-12-25 | Os 12 pedidos dão o esperado; ficou a reserva 10 do `cliente1` (paga, Pendente) |

## Guia do Frontend (`MyHotels_Frontend_Guia.html`)

| Passo | O que se faz | Ficheiros | Estado | Quem | Data | Notas |
|---|---|---|---|---|---|---|
| 1.a–1.b | Projeto `MyHotelsMAUI` (MAUI Blazor Hybrid, .NET 8) na solução `MyHotelsAPI`; correr em Windows | | ✅ | Claude | 2026-12-26 | Em 2026-12-27 os seis projetos passaram para a solução `MyHotelsFrontend` (pasta `MyHotelsFrontend`) |
| 2.a–2.b | Projeto `MyHotelsBlazor` (Web, .NET 8, Servidor, **Global**) | | ✅ | Claude | 2026-12-26 | |
| 3.a–3.b | 4 RCL (`RCLAPI`, `RCLComum`, `RCLAlojamentos`, `RCLReservas`), sem "Páginas e visualizações de suporte"; limpar exemplos | | ✅ | Claude | 2026-12-26 | |
| 4.a | Referências entre projetos (só para baixo) | `.csproj` | ✅ | Claude | 2026-12-26 | |
| 4.b | `Microsoft.Extensions.Http` 8.0.1 no MAUI | `MyHotelsMAUI.csproj` | ✅ | Claude | 2026-12-26 | |
| 4.c–4.d | CSS, ícone, menu e logótipo para a `RCLComum`; caminhos `_content/RCLComum/` | `index.html`, `App.razor`, `RCLComum/wwwroot/` | ✅ | Claude | 2026-12-26 | Logótipo e favicon de `docs/logo` |
| 4.e | `AppConfig` (porta da API / túnel) | `RCLAPI/AppConfig.cs` | ✅ | Claude | 2026-12-26 | `ApiUrlLocal` = `https://localhost:7046/` (a porta da API do Rodrigo, que vai no Git) |
| 4.f | Os 6 `_Imports.razor` | | ✅ | Claude | 2026-12-26 | |
| 4.g | Menu e páginas provisórias | `NavMenu.razor`, `AlojamentosComponent`, `ReservasComponent` | ✅ | Claude | 2026-12-26 | |
| 4.h–4.j | `Routes.razor` (2), `Program.cs`, `MauiProgram.cs` | | ✅ | Claude | 2026-12-26 | |
| 4.k | Pasta `images` e Home | `wwwroot/images/myhotels.png` (= `docs/logo/logo-myhotels.png`), `Home.razor` (2) | ✅ | Claude | 2026-12-26 | |
| 4.l | `EstadoApi` (teste de ligação à API) | `RCLAPI/EstadoApi.razor` | ✅ | Claude | 2026-12-26 | |
| 4.m | Ícone e ecrã de arranque do MAUI com o logótipo | `Resources/AppIcon/appiconfg.svg`, `Resources/Splash/splash.svg`, `MyHotelsMAUI.csproj` | ✅ | Claude | 2026-12-26 | Cor `#12355B` (desde 2026-12-27: `#0D0D0D`, logótipo preto e dourado) |
| 5.a–5.c | Correr: Web, Windows, Android (com túnel), tudo ao mesmo tempo | | ✅ | Claude | 2026-12-26 | Web: estilos, logótipo, "200 OK em https://localhost:7046/api/hoteis", F5 em `/alojamentos` sem 404. MAUI: compila (Windows e Android); não foi aberto |
| 6.a–6.f | Apagar o provisório; pacotes; ícones do `Ficha8_Recursos.zip`; `app.css` | | ✅ | Rodrigo, com o Claude | 2026-12-27 | Os ícones não vieram do zip (não o tínhamos): foram desenhados de novo, com os mesmos nomes. Decisão do Marco (2026-12-27): ficam estes, não se trocam pelos do zip. Até ao 11 o MAUI não compila |
| 7.a–7.e | DTOs, serviços, favoritos, carrinho e sessão | `RCLAPI/*` | ✅ | Claude | 2026-12-27 | Copiado do guia |
| 8.a–8.e | Componentes, barra de topo, página Registar | `RCLComum/*` | ✅ | Claude | 2026-12-27 | Copiado do guia |
| 9.a–9.b | Home, Alojamento, Favoritos; Carrinho, NovaReserva, MinhasReservas, DetalheReserva | `RCLAlojamentos/*`, `RCLReservas/*` | ✅ | Claude | 2026-12-27 | Copiado do guia |
| 10.a–10.f | App Web: sessão com cookie, Entrar, `Program.cs` | `MyHotelsBlazor/*` | ✅ | Rodrigo, com o Claude | 2026-12-27 | Compila (5 projetos, 0 falhas) e arranca com a API |
| 11.a–11.c | App MAUI: sessão no SecureStorage, Entrar, `MauiProgram.cs` | `MyHotelsMAUI/*` | 🟡 | Claude | 2026-12-27 | 11.a e 11.b feitos: a solução inteira compila com 0 erros e 0 avisos. 11.c (correr) por fazer: abrir no Visual Studio (Windows Machine) |
| 12.a–12.b | Roteiro do cliente (18 passos); comparar com as figuras do enunciado | | 🟡 | Rodrigo, com o Claude | 2026-12-27 | Web: os 18 passos passam e a Home bate com as figuras. Falta o MAUI (depois da secção 11) e ver em ecrã de telemóvel. Interface muito diferente = reprovação |

## Depois destes guias

| O quê | Estado |
|---|---|
| Relatório (regras de negócio das três aplicações), PDF e ZIP de entrega | ⬜ |
