# Sessão 03: enunciado V2, guia da API e guia do frontend

| | |
|---|---|
| **Data** | 2026-11-25 |
| **Quem** | Marco, com o Claude |
| **Passos do guia no fim da sessão** | Gestão: secções 1 e 2 feitas, mas 2.2 e 2.3 **a atualizar** para a V2 (secção 5 deste registo). API e frontend: guias novos, por começar |

---

## 1. O que mudou na versão 2 do enunciado

Comparada a V1 com a V2 (`ISEC\PWEB\TP`) e lidos os materiais das aulas práticas (fichas 6 e 7, em `ISEC\PWEB\Pratica`).

| Na V2 | Impacto |
|---|---|
| Sai o perfil **Fornecedor** | Nenhum: o guia já não o tinha |
| "Gestão dos preços e stocks" passa a **"Gestão dos preços dos alojamentos"**; sai "alterar o preço base para preço final, aplicando uma percentagem" | **Sai do trabalho**: o alojamento passa a ter um só `Preco` |
| Sai "Gerir os modos de disponibilização" das funções da Gestão | **Sai do trabalho**: a entidade `ModoDisponibilizacao`, a tabela e as páginas. O filtro "disponibilização" da listagem são os filtros de estado (ativo/inativo, reservável/só listagem), que já existiam |
| A interface tem de ser **similar às figuras**, sob pena de reprovação | Pesa sobretudo no frontend |
| Frisos: escolher um hotel mostra noutro friso os alojamentos desse hotel e as características; **máximo 3 frisos** | Para as páginas do frontend |
| PDF da entrega: nomes, números, ramos e cursos de **todos** os alunos juntos (ex. `JoaoSilva2022500145RDAPLAnaBarros2022500189RSICE`); ZIP `nomealuno1numaluno1_nomealuno2numaluno2_TP20262027.zip` | Secção 11.5 do guia da Gestão |
| "Actualizar os stocks" e "Gerir as listagens de alojamentos que não estejam para reserva" | Ficam iguais |

## 2. Decisões do grupo (Marco, 2026-11-25)

Numa primeira versão desta sessão o Claude tinha mantido tudo e proposto decisões. O Marco decidiu:

| Decisão | Porquê |
|---|---|
| **O que a V2 deixou de pedir sai do trabalho** (modos de disponibilização, preço base + percentagem) | O trabalho ainda está no início (secção 2 da Gestão); menos código para manter e defender |
| **A API segue a ficha 6**: listar, ver, criar, alterar e apagar (hotéis, categorias, alojamentos), adaptada ao enunciado (destaque e disponibilidade) | "Nesta fase é seguir as funcionalidades dos guias das aulas, adaptado ao enunciado" |
| **Duas soluções**: `MyHotels` (Gestão) e `MyHotelsAPI` (API + frontend da ficha 7), na pasta `MyHotelsAPI` do repositório | Pedido do Marco; o frontend fica com a API para arrancarem juntos |
| **Logótipo** feito no Claude Design e integrado nas três aplicações | Pedido do Marco |

Mantêm-se as outras decisões dos guias: nomes `RCLAlojamentos` e `RCLReservas`; os GET da API só mostram o que está ativo.

## 3. Guias

| Ficheiro | O que mudou nesta sessão |
|---|---|
| `docs/MyHotels_Gestao_Guia.html` | **Código e texto.** Sem `ModoDisponibilizacao` (entidade, contexto, dados de exemplo, secção 6.2 das páginas, menu); `Alojamento` com um só `Preco` (formulários, Detalhes, Apagar, listagem, página Preços e stocks sem a "percentagem para todos"); MER, regras de negócio (RN08, RN09, RN10, RN15), testes, árvore do projeto; secções 6.3 a 6.6 passam a 6.2 a 6.5; 15 tabelas (eram 16); logótipo no menu e na página inicial (sem sessão), favicon novo; 0.2 com as decisões da V2; 11.4 e 11.5 com as duas soluções |
| `docs/MyHotels_API_Guia.html` | **Refeito.** Solução nova `MyHotelsAPI`; CRUD da ficha 6 para hotéis (com a morada aninhada), categorias e alojamentos, imagens em Base64 (`Imagens.cs`), DTOs de entrada com validações, códigos de erro novos (`*_NOME_REPETIDO`, `*_COM_ALOJAMENTOS`, `ALOJAMENTO_COM_RESERVAS`, `HOTEL_INEXISTENTE`, `CATEGORIA_INEXISTENTE`, `IMAGEM_*`, `GRAVACAO_RECUSADA`); roteiro de 34 pedidos |
| `docs/MyHotels_Frontend_Guia.html` | Os seis projetos na solução `MyHotelsAPI`; logótipo no menu (`RCLComum`) e na Home, favicon, e o passo novo 4.m (ícone e ecrã de arranque do MAUI) |
| `docs/logo/` (novo) | `logo-myhotels.png` (fundo claro), `logo-myhotels-branco.png` (fundo escuro), `favicon.png`, `logo-simbolo.png` (512 px), `appiconfg.svg` e `splash.svg` (MAUI) |

O logótipo foi desenhado no canvas do Claude Design "MyHotels Imagens" (o mesmo das imagens de exemplo), na fila nova "Logótipo": um "M" feito de dois telhados, com uma porta e uma estrela douradas, nas cores da Gestão (azul-marinho `#12355B` e dourado `#D5B403`). Os PNG foram exportados com fundo transparente.

Ficheiros já copiados para o projeto pelo Claude (como as imagens da secção 1.d): `GestaoHoteis/wwwroot/img/logo-myhotels.png`, `GestaoHoteis/wwwroot/img/logo-myhotels-branco.png` e `GestaoHoteis/wwwroot/favicon.png` (substituído).

## 4. Como foi verificado

Tudo numa cópia à parte, fora do projeto do grupo, com uma base de dados de teste (`MyHotelsPWebVerif2`, apagada no fim):

- **Gestão**: o código foi extraído do guia antigo, alterado, compilado (0 erros, 0 avisos), com migration nova e dados de exemplo (5 hotéis, 23 alojamentos, preços 114,00 € etc.). Testado no browser com o administrador: menu sem "Disponibilização", logótipo, Preços e stocks a gravar preço e unidades, Detalhes com "Preço por noite", criar um alojamento novo. Depois, o código foi posto no guia e extraído outra vez: igual ao testado.
- **API**: compilou com 0 erros e 0 avisos; os 34 pedidos do roteiro dão o esperado (201, 204, 400, 404, 405, 409), incluindo a morada apagada com o hotel. O Swagger tem 19 operações em 10 endereços. O código extraído do guia é igual ao testado.
- **Frontend**: Web, Windows e Android compilam (0 erros, 0 avisos); a app Web foi aberta no browser com a API a correr: logótipo no menu e na Home, teste da API verde. O MAUI não foi executado (só compilado).

## 5. O que mudar no projeto (feito até à secção 2, com o guia antigo)

O projeto do grupo está igual ao guia antigo nas secções 1 e 2. Ainda não há migration, por isso basta mudar os ficheiros:

| Ficheiro | O que fazer |
|---|---|
| `Entities/ModoDisponibilizacao.cs` | **Apagar** (clique direito > Excluir) |
| `Entities/Alojamento.cs` | Colar de novo o do guia (2.2): sai `PrecoBase`, `Margem`, `PrecoFinal`, `CalculaPrecoFinal` e a relação com o modo; entra `Preco` |
| `Entities/ReservaItem.cs` | Colar de novo (só muda um comentário) |
| `Data/ApplicationDbContext.cs` | Colar de novo o do guia (2.3): sai o `DbSet` dos modos, o índice, a relação `SetNull`, a coluna calculada; o CHECK passa a `CK_Alojamentos_Preco` |

Depois: Compilar (0 erros) e seguir para o 3.a. Os passos seguintes já estão no guia novo.

## 6. Lembretes que continuam em aberto

- [ ] NIF no `ApplicationUser` (antes do passo 4.a da Gestão).
- [ ] Reler o porquê de cada entidade.
- [ ] Contar ao colega as decisões da secção 2 e as duas soluções.

## 7. Por fazer

- Aplicar a secção 5 ao projeto (Marco).
- Commit desta sessão (os três guias, `docs/logo`, as imagens do logótipo no `wwwroot`, o progresso e este ficheiro). O Claude não fez commit.
