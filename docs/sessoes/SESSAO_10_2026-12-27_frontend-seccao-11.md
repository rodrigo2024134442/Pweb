# Sessão 10: frontend, secção 11 (2026-12-27)

| | |
|---|---|
| **Quem** | Marco, com o Claude |
| **Passos do guia no fim da sessão** | Frontend: 11.a e 11.b feitos; falta correr o MAUI (11.c) e o roteiro no MAUI (12) |

## 1. O que foi feito

- Pull dos commits do Rodrigo (secções 6 a 10 e Dev Tunnel).
- Decisão do Marco: os ícones desenhados pelo Rodrigo ficam; não se trocam pelos do `Ficha8_Recursos.zip`.
- Secção 11 no `MyHotelsMAUI`, com o código do guia: `Sessao/SessaoMaui.cs`, `Sessao/EstadoAutenticacaoMaui.cs`, `Components/Pages/Conta/Entrar.razor`, e novos `MainLayout.razor`, `Routes.razor`, `_Imports.razor`, `MauiProgram.cs`, `wwwroot/index.html` e `MyHotelsMAUI.csproj` (sai o `ItemGroup` com as pastas vazias).

## 2. Como foi verificado

- A solução `MyHotelsAPI` inteira compila com 0 erros e 0 avisos (com o MAUI).
- Não foi possível abrir a janela do MAUI fora do Visual Studio: a compilação sem pacote MSIX (pela linha de comandos) falha num ficheiro do Windows App SDK. No Visual Studio (Windows Machine) não há esse problema.

## 3. Lembretes

- [ ] Marco: no Visual Studio, projeto de arranque `MyHotelsMAUI` > Windows Machine > ▶ (com a API a correr); fazer o roteiro do cliente (secção 12) no MAUI.
- [ ] Commit e push.

## 4. Três soluções (decisão do Marco)

O enunciado V2 fala em três aplicações e não diz quantas soluções do Visual Studio usar. Passou-se para três:

| Solução | Pasta | Projetos |
|---|---|---|
| `MyHotels.sln` | raiz do repositório | `GestaoHoteis` |
| `MyHotelsAPI.sln` | `MyHotelsAPI` | `RESTfulAPI` |
| `MyHotelsFrontend.sln` | `MyHotelsFrontend` | `MyHotelsMAUI`, `MyHotelsBlazor`, `RCLAPI`, `RCLComum`, `RCLAlojamentos`, `RCLReservas` |

- As seis pastas do frontend foram movidas, sem mudar código (as referências entre elas são relativas e nenhuma aponta para a API).
- As três soluções compilam com 0 erros e 0 avisos.
- Guias atualizados: frontend (introdução, 0.3, 1.a cria a solução nova, 2.a, 3.a, 4.a, 5.c com duas janelas do Visual Studio, 13.1, 13.2), API (0.x, 1.a e a árvore do repositório) e Gestão (lista do ZIP).
- Para correr: janela 1 com `MyHotelsAPI` (▶ na API), janela 2 com `MyHotelsFrontend` (▶ no MAUI ou na Web).
- O Rodrigo tem de fazer `git pull` antes de mexer no frontend.

## 5. Uma solução com tudo (decisão do Marco)

- A solução da Gestão passou de `MyHotels.sln` para `MyHotelsGestao.sln` (só mudou o nome do ficheiro).
- Novo `MyHotels.sln` na raiz, com os 8 projetos (Gestão, API e frontend), para abrir e correr tudo numa só janela do Visual Studio (Vários projetos de inicialização). O MAUI tem "Implantar" ligado, para correr em Windows Machine.
- Ficam quatro soluções: `MyHotelsGestao`, `MyHotelsAPI`, `MyHotelsFrontend` e `MyHotels` (as três juntas). Todas compilam com 0 erros e 0 avisos.
- Guias e progresso atualizados com os nomes novos.

## 6. Visual novo (decisão do Marco)

- **Logótipo:** preto e dourado, com 5 estrelas douradas em arco por cima do edifício, e "MyHotels" em letra serifada. Ficheiros em `docs/logo`, na Gestão (`wwwroot/img`, `favicon.png`), na `RCLComum` (`logo-myhotels-branco.png`, `favicon.png`) e no MAUI (`appiconfg.svg`, `splash.svg`, cor `#0D0D0D` no `.csproj`).
- **Tema das apps (Web e MAUI):** variáveis do `RCLComum/wwwroot/app.css` (preto `#0d0d0d`, dourado `#c9a227`, marfim `#f6f3ee`, títulos em Georgia), barra com linha dourada, cartões dos frisos pretos com título dourado, cartões dos alojamentos brancos com sombra e preço dourado, "A nossa sugestão" numa caixa com borda dourada. As fotografias enchem o espaço (`object-fit: cover`); o logótipo e a "sem imagem" continuam inteiros (`ImagemCatalogo`). A disposição das figuras do enunciado não mudou.
- **Gestão:** menu lateral preto com dourado; botões principais pretos.
- **Fotografias** (Pexels, licença gratuita, 800×533, 30 a 95 KB), em `GestaoHoteis/wwwroot/img/seed/*.jpg`; o `Inicializacao.cs` passou a ler `.jpg`:

| Ficheiro | Pexels |
|---|---|
| hotel-lisboa.jpg | https://www.pexels.com/photo/15743292/ |
| hotel-porto.jpg | https://www.pexels.com/photo/23628369/ |
| hotel-coimbra.jpg | https://www.pexels.com/photo/20332845/ (um prédio do Porto, escolha do Marco) |
| hotel-algarve.jpg | https://www.pexels.com/photo/34993098/ |
| hotel-madeira.jpg | https://www.pexels.com/photo/36444091/ |
| quarto-standard.jpg | https://www.pexels.com/photo/14021918/ |
| quarto-superior.jpg | https://www.pexels.com/photo/15271518/ |
| suite.jpg | https://www.pexels.com/photo/36916378/ |
| apartamento-t0.jpg | https://www.pexels.com/photo/6782426/ |
| apartamento-t1.jpg | https://www.pexels.com/photo/6920439/ |
| apartamento-t2.jpg | https://www.pexels.com/photo/29640156/ |

- **Verificado** numa base de dados de teste (criada, semeada e apagada no fim): a Home, o detalhe do alojamento e a Gestão, no PC e em ecrã de telemóvel. As 4 soluções compilam com 0 erros e 0 avisos.
- **Falta:** recriar a `MyHotelsPWeb` (as fotografias só entram quando a base de dados é semeada de novo) e ver o MAUI com o visual novo.
- Guias: nota no topo dos três; nomes `.jpg` no guia da Gestão; cor do MAUI no guia do frontend. Os excertos de CSS dos guias ainda mostram as cores antigas.

## 7. Ajustes ao visual (pedido do Marco)

- O logótipo fica só na barra de topo: os cartões "Todos os hotéis" e "Todas as categorias" passaram a mostrar quatro quadrados dourados e "VER TODOS" (`RCLComum/wwwroot/images/todos.svg`, `Recursos.Todos`).
- Por cima de cada friso, só o título: "Hotéis", "Categorias" e o dos alojamentos (parâmetro `Titulo` do `Carrossel`, com uma marca dourada à esquerda). A Home tem um `<h1>` escondido, para leitores de ecrã.
- Letra: uma só família em toda a app (Segoe UI no Windows, Roboto no Android); a serifada fica só no logótipo. "A nossa sugestão" passou a etiqueta pequena, dourada, em maiúsculas, como o subtítulo do logótipo.
- Visto na Web, com a `MyHotelsPWeb` (só leituras).

## 8. Cabeçalho da Home e Gestão com o mesmo visual (pedido do Marco)

- **Home:** sem os cartões "Todos" nos frisos. O logótipo está num cabeçalho preto, com a largura do conteúdo, por cima dos frisos (`Home.razor` + `Home.razor.css` novo). Clicar num hotel ou numa categoria filtra; clicar outra vez no mesmo, ou em "✕ Ver todos os alojamentos", tira o filtro. Saiu o `todos.svg` e o `Recursos.Todos`.
- **Gestão**, com o visual das apps:
  - fundo marfim e a letra Segoe UI/Roboto;
  - barra de cima preta com a linha dourada e os ícones brancos (`MainLayout.razor.css`, `TopBar.razor.css`);
  - entrada do menu atual a dourado (`NavMenu.razor.css`);
  - cabeçalho das tabelas preto com a letra dourada, incluindo os botões de ordenar da QuickGrid;
  - cartões do painel com sombra, ligações e foco dourados (`wwwroot/app.css`).
- Visto no browser: a Home, o Painel, os Hotéis e as Reservas. Compila com 0 erros e 0 avisos.
- Nota: o LocalDB falhou duas vezes ao arrancar ("SQL Server process failed to start"); um `sqllocaldb start mssqllocaldb` resolveu.
- **Correção:** a Gestão (`Program.cs`, antes do `GetPendingMigrationsAsync`) e a API (`Data/VerificacaoBaseDados.cs`, passo 1) tentam ligar-se à base de dados até 6 vezes, com 5 s entre tentativas. O LocalDB desliga-se quando ninguém o usa e às vezes falha ao voltar a arrancar ("Error occurred during LocalDB instance startup"); antes, a Gestão e a API paravam logo nessa exceção.
- **LocalDB recriado:** o `sqlservr.exe` falhava às vezes ao arrancar (registo do Windows: SQLLocalDB, erro 575, "A aplicação não conseguiu arrancar corretamente"). Não era da base de dados nem do design. Foram feitas cópias de segurança (`FrutariaPWeb`, `FrutariaPWebF8` e `MyHotelsPWeb`, em `Desktop\PWEB\TP\*_copia_2026-12-27.bak`) e depois apagadas as três bases de dados; a instância `MSSQLLocalDB` foi apagada e criada de novo, e a `MyHotelsPWeb` foi recriada (`Update-Database` e a Gestão para os dados de exemplo). Testado: com o LocalDB desligado, a API e a Gestão arrancaram bem duas vezes seguidas.
- **Causa verdadeira (descoberta depois):** os comandos de base de dados que corri pela app Claude criaram um segundo LocalDB, numa cópia isolada do AppData, que bloqueava os ficheiros `.mdf` do LocalDB do Visual Studio. Parei-o; o LocalDB do Marco (o do VS) foi arrancado no terminal dele e tem a `MyHotelsPWeb` ONLINE (5 hotéis, 23 alojamentos). As bases de dados da Frutaria já não existem; as cópias estão nos `.bak` acima.

## 9. Correções dos testes (tarde)

- **Crash ao remover o último alojamento do carrinho.** O `Carrinho.razor` (e o `NovaReserva.razor`) mostravam `Estado.Hotel!.Nome`. Ao remover o último, o Estado fica sem hotel antes de a lista ser recarregada, e o Blazor redesenha a página entre os dois `await` → NullReferenceException. Agora o nome vem de `detalhe.Itens[0].Alojamento.Hotel.Nome`.
- **Frisos de hotéis e categorias:** com um cartão escolhido, os outros ficam a preto e branco (`CartaoFriso` com o parâmetro `Apagado`, `filter: grayscale(1)`). O `Carrossel` ganhou o parâmetro `Acao` (à direita do título), usado na Home para "Ver todos" (hotéis) e "Ver todas" (categorias). Saiu o botão "✕ Ver todos os alojamentos".
- **Datas em dd/mm/aaaa no MAUI (Windows):** os textos já usavam `Formatos.Dia`; as caixas `<input type="date">` são desenhadas pelo WebView2, que segue a língua do Windows (em inglês: mm/dd/aaaa). No `MainPage.xaml.cs`, o `BlazorWebViewInitializing` passa `CoreWebView2EnvironmentOptions { Language = "pt-PT" }`. (Primeiro tentou-se esconder a data da caixa e pôr texto por cima, com CSS; desfeito, por ser um remendo.)
- **"Reservar agora"** na página do alojamento: põe 1 unidade no carrinho (se ainda lá não estiver) e abre o carrinho. Se o carrinho for de outro hotel, abre o `ModalAdicionarCarrinho` (parâmetro novo `IrParaCarrinho`).
- **API parada no Android rebentava a página** ("Ocorreu um erro inesperado"): no Android o HttpClient usa a rede do Java e as falhas podem chegar como exceções do Java, não como `HttpRequestException`. O `ApiClienteBase.EnviarAsync` tem agora um `catch (Exception)` final que devolve `SEM_LIGACAO`.
- **Dev Tunnel novo:** o anterior (`c9t351tm`) não era da conta do Marco; o novo é Persistente e **Público** (um túnel Privado devolve a página de login às apps). `ApiUrlTunel = "https://zt2vg10m-7046.uks1.devtunnels.ms/"`; `UsarTunel` volta a `false` depois dos testes.
- **Arrancar a API sem depuração** (Configurar Projetos de Inicialização > RESTfulAPI > "Iniciar sem depuração"): com as três apps na mesma sessão de depuração, parar a API parava tudo (passo 18 do roteiro). Para o túnel, a API arranca sozinha (projeto de inicialização único, ▶ https > Túneis de Desenvolvimento) e o MAUI com Depurar > Iniciar Nova Instância.
- **Testes do MAUI:** roteiro feito em Windows, no emulador Android (telemóvel) e num emulador de tablet (ao alto e ao largo), com o túnel.
- **Menu da Gestão:** "Preços e stocks" partia-se em 2 linhas e ficava por cima de "Só listagem" (visto pelo Rodrigo). As entradas têm altura fixa (2.6rem); `NavMenu.razor.css` passa a ter `white-space: nowrap; overflow: hidden` no `.nav-link`.
