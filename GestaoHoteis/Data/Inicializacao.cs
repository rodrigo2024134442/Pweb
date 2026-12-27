using GestaoHoteis.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GestaoHoteis.Data;

// Cria os dados sem os quais a aplicação não se consegue usar (os perfis e os utilizadores
// de arranque) e os dados de demonstração (hotéis, alojamentos, reservas...).
// A classe é static: não guarda dados nem se criam objetos dela. Serve só para
// arrumar os métodos abaixo, que o Program.cs chama em cada arranque da aplicação.
public static class Inicializacao
{
    // A palavra-passe de todos os utilizadores de demonstração. Só para desenvolvimento:
    // cumpre as regras do Identity (maiúscula, minúscula, dígito e símbolo, 6 ou mais).
    public const string PasswordDemo = "Is3C..00";

    // Recebe os dois serviços do Identity que gerem utilizadores e perfis.
    // Não os cria: é o Program.cs, que chama este método, que os entrega.
    // É async porque cada operação vai à base de dados; o await liberta a thread
    // enquanto se espera pela resposta.
    public static async Task CriaDadosIniciais(UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        // Os perfis (roles) por omissão: Admin, Funcionario e Cliente.
        foreach (var perfil in Perfis.Todos)
        {
            // Só cria o perfil se ainda não existir. Este método corre em todos
            // os arranques e não pode criar os mesmos dados duas vezes.
            if (!await roleManager.RoleExistsAsync(perfil))
            {
                await roleManager.CreateAsync(new IdentityRole(perfil));
            }
        }

        // Os dois utilizadores sem os quais ninguém entraria na aplicação:
        // um administrador e um funcionário.
        await CriaUtilizador(userManager, "admin@myhotels.pt", "Administrador", "MyHotels",
            Perfis.Admin, EstadoUtilizador.Activo,
            new Morada { Rua = "Rua Pedro Nunes", Localidade = "Quinta da Nora", Cidade = "Coimbra", CodigoPostal = "3030-199", Pais = "Portugal" });

        await CriaUtilizador(userManager, "funcionario@myhotels.pt", "Filipe", "Rocha",
            Perfis.Funcionario, EstadoUtilizador.Activo,
            new Morada { Rua = "Avenida Sá da Bandeira 33", Localidade = "Santo António dos Olivais", Cidade = "Coimbra", CodigoPostal = "3000-351", Pais = "Portugal" });
    }

    // Cria um utilizador com um perfil, se ainda não existir nenhum com este email.
    // Devolve o utilizador (o novo ou o que já existia).
    private static async Task<ApplicationUser> CriaUtilizador(UserManager<ApplicationUser> userManager,
        string email, string nome, string apelido, string perfil, string estado,
        Morada? morada = null, long? nif = null, string? telemovel = null)
    {
        var existente = await userManager.FindByEmailAsync(email);
        if (existente is not null)
        {
            return existente;
        }

        // Aqui é só um objeto em memória; ainda nada foi gravado.
        var utilizador = new ApplicationUser
        {
            UserName = email,
            Email = email,
            Nome = nome,
            Apelido = apelido,
            morada = morada,
            NIF = nif,
            Telemovel = telemovel,
            Estado = estado,
            // Conta já confirmada: o Program.cs pode exigir confirmação para fazer login.
            EmailConfirmed = true,
            PhoneNumberConfirmed = true
        };

        // Grava o utilizador. A palavra-passe não é guardada: guarda-se o seu hash.
        var resultado = await userManager.CreateAsync(utilizador, PasswordDemo);
        if (!resultado.Succeeded)
        {
            throw new InvalidOperationException(
                $"Não foi possível criar {email}: " + string.Join("; ", resultado.Errors.Select(e => e.Description)));
        }

        // Dá-lhe o perfil: uma linha na tabela AspNetUserRoles.
        await userManager.AddToRoleAsync(utilizador, perfil);
        return utilizador;
    }

    // Povoamento da aplicação: clientes, hotéis, categorias, alojamentos, reservas
    // e pagamentos de demonstração, para se ver cada funcionalidade a funcionar sem
    // inserir nada à mão. Só corre se ainda não houver hotéis: nunca duplica dados.
    // As imagens são lidas da pasta wwwroot/img/seed; se faltarem, os registos ficam sem imagem.
    public static async Task CriaDadosExemplo(ApplicationDbContext context,
        UserManager<ApplicationUser> userManager, string pastaImagens)
    {
        if (await context.Hoteis.AnyAsync())
        {
            return;
        }

        // Lê uma imagem da pasta. Se o ficheiro não existir, devolve null.
        byte[]? Le(string ficheiro)
        {
            var caminho = Path.Combine(pastaImagens, ficheiro);
            return File.Exists(caminho) ? File.ReadAllBytes(caminho) : null;
        }

        // O nome do ficheiro, só se existir (vai para UrlImagem).
        string? NomeSeExiste(string ficheiro) => File.Exists(Path.Combine(pastaImagens, ficheiro)) ? ficheiro : null;

        // ---------- Clientes ----------
        // Quatro clientes, um em cada estado: dois ativos, um pendente e um inativo.
        var ana = await CriaUtilizador(userManager, "cliente1@myhotels.pt", "Ana", "Ferreira",
            Perfis.Cliente, EstadoUtilizador.Activo,
            new Morada { Rua = "Rua das Flores 12", Localidade = "Baixa", Cidade = "Porto", CodigoPostal = "4050-262", Pais = "Portugal" },
            213456001, "912345678");
        var bruno = await CriaUtilizador(userManager, "cliente2@myhotels.pt", "Bruno", "Costa",
            Perfis.Cliente, EstadoUtilizador.Activo,
            new Morada { Rua = "Rua do Ouro 80", Localidade = "Baixa", Cidade = "Lisboa", CodigoPostal = "1100-062", Pais = "Portugal" },
            224567004, "923456789");
        await CriaUtilizador(userManager, "cliente3@myhotels.pt", "Carla", "Mendes",
            Perfis.Cliente, EstadoUtilizador.Pendente,
            new Morada { Rua = "Largo da Sé 3", Localidade = "Sé", Cidade = "Braga", CodigoPostal = "4700-010", Pais = "Portugal" },
            235678007, "934567890");
        await CriaUtilizador(userManager, "cliente4@myhotels.pt", "Diogo", "Santos",
            Perfis.Cliente, EstadoUtilizador.Inactivo,
            new Morada { Rua = "Rua Direita 21", Localidade = "Centro", Cidade = "Faro", CodigoPostal = "8000-215", Pais = "Portugal" },
            246789000, "965678901");

        // ---------- Categorias ----------
        Categoria Cat(string nome, int ordem, string imagem) =>
            new() { Nome = nome, Ordem = ordem, UrlImagem = NomeSeExiste(imagem), Imagem = Le(imagem) };

        var standard = Cat("Quarto Standard", 1, "quarto-standard.jpg");
        var superior = Cat("Quarto Superior", 2, "quarto-superior.jpg");
        var suite = Cat("Suite", 3, "suite.jpg");
        var t0 = Cat("Apartamento T0", 4, "apartamento-t0.jpg");
        var t1 = Cat("Apartamento T1", 5, "apartamento-t1.jpg");
        var t2 = Cat("Apartamento T2", 6, "apartamento-t2.jpg");
        context.Categorias.AddRange(standard, superior, suite, t0, t1, t2);

        // ---------- Hotéis ----------
        Hotel H(string nome, string tipo, int estrelas, string descricao, string imagem, Morada morada) =>
            new() { Nome = nome, Tipo = tipo, Estrelas = estrelas, Descricao = descricao, UrlImagem = NomeSeExiste(imagem), Imagem = Le(imagem), morada = morada };

        var lisboa = H("MyHotels Lisboa Avenida", TipoEstabelecimento.Hotel, 5,
            "Hotel de luxo no coração de Lisboa, a dois passos da Avenida da Liberdade.", "hotel-lisboa.jpg",
            new Morada { Rua = "Avenida da Liberdade 200", Localidade = "Santo António", Cidade = "Lisboa", CodigoPostal = "1250-147", Pais = "Portugal" });
        var porto = H("MyHotels Porto Ribeira", TipoEstabelecimento.Hotel, 4,
            "Quartos com vista para o rio Douro, junto à Ribeira.", "hotel-porto.jpg",
            new Morada { Rua = "Cais da Ribeira 15", Localidade = "Ribeira", Cidade = "Porto", CodigoPostal = "4050-509", Pais = "Portugal" });
        var coimbra = H("MyHotels Coimbra Universidade", TipoEstabelecimento.Hotel, 4,
            "A poucos minutos a pé da Universidade e do centro histórico.", "hotel-coimbra.jpg",
            new Morada { Rua = "Rua Larga 45", Localidade = "Alta", Cidade = "Coimbra", CodigoPostal = "3004-516", Pais = "Portugal" });
        var algarve = H("MyHotels Algarve Marina", TipoEstabelecimento.Aparthotel, 4,
            "Apartamentos com cozinha, junto à marina e às praias do Algarve.", "hotel-algarve.jpg",
            new Morada { Rua = "Avenida da Marina 8", Localidade = "Vilamoura", Cidade = "Loulé", CodigoPostal = "8125-401", Pais = "Portugal" });
        var madeira = H("MyHotels Madeira Atlântico", TipoEstabelecimento.Aparthotel, 5,
            "Aparthotel com vista para o oceano, na zona balnear do Funchal.", "hotel-madeira.jpg",
            new Morada { Rua = "Estrada Monumental 120", Localidade = "Lido", Cidade = "Funchal", CodigoPostal = "9000-100", Pais = "Portugal" });
        context.Hoteis.AddRange(lisboa, porto, coimbra, algarve, madeira);

        // ---------- Alojamentos ----------
        // Cria um alojamento. A imagem é a da categoria. Quem não passar ativo/reservavel
        // fica ativo e reservável. As regras da classe e da base de dados são cumpridas:
        // um alojamento ativo e reservável tem sempre unidades.
        Alojamento A(Hotel hotel, Categoria categoria, string nome, string descricao, decimal preco,
            int capacidade, int unidades, bool ativo = true, bool reservavel = true) => new()
        {
            hotel = hotel,
            categoria = categoria,
            Nome = nome,
            Descricao = descricao,
            Preco = preco,
            Capacidade = capacidade,
            Unidades = unidades,
            Ativo = ativo,
            ParaReserva = reservavel,
            UrlImagem = categoria.UrlImagem,
            Imagem = categoria.Imagem
        };

        // Lisboa
        var lisDuplo = A(lisboa, standard, "Quarto Duplo Standard", "Cama de casal, casa de banho privativa e ar condicionado.", 114, 2, 12);
        var lisTwin = A(lisboa, standard, "Quarto Twin Standard", "Duas camas individuais, ideal para amigos ou colegas.", 114, 2, 8);
        var lisSuperior = A(lisboa, superior, "Quarto Superior Vista Cidade", "Quarto amplo, andar alto, com varanda e vista sobre Lisboa.", 156, 3, 10);
        var lisFamiliar = A(lisboa, superior, "Quarto Familiar Superior", "Duas zonas de dormir, pensado para famílias.", 192, 4, 6);
        var lisJunior = A(lisboa, suite, "Suite Júnior", "Suite com sala de estar e banheira de hidromassagem.", 262.5m, 3, 5);
        var lisPresidencial = A(lisboa, suite, "Suite Presidencial", "A melhor suite do hotel: 90 m2, terraço privado e mordomo.", 600, 4, 1);
        var lisObras = A(lisboa, standard, "Quarto Standard (em remodelação)", "Quarto em obras, só para consulta: ainda não aceita reservas.", 108, 2, 0, reservavel: false);

        // Porto
        var porDuplo = A(porto, standard, "Quarto Duplo Standard", "Quarto acolhedor, a cinco minutos da Ribeira.", 96, 2, 14);
        var porSuperior = A(porto, superior, "Quarto Superior Rio", "Quarto com vista para o rio Douro.", 138, 3, 9);
        var porSuite = A(porto, suite, "Suite Ribeira", "Suite com varanda sobre o rio e jantar incluído.", 312.5m, 3, 4);
        var porPack = A(porto, superior, "Pack Fim de Semana Romântico", "Duas noites com champanhe, jantar e visita a uma cave do Porto.", 368, 2, 6);

        // Coimbra
        var coiDuplo = A(coimbra, standard, "Quarto Duplo Standard", "Quarto simples e confortável, no centro de Coimbra.", 80.5m, 2, 15);
        var coiTriplo = A(coimbra, standard, "Quarto Triplo Standard", "Uma cama de casal e uma individual.", 103.5m, 3, 6);
        var coiSuite = A(coimbra, suite, "Suite Universidade", "Suite com secretária, sala e vista para a Alta.", 204, 3, 3);
        var coiMondego = A(coimbra, superior, "Quarto Superior Mondego", "Retirado temporariamente da venda.", 120.75m, 3, 4, ativo: false);

        // Algarve
        var algEstudio = A(algarve, t0, "Estúdio Marina", "Estúdio com kitchenette e varanda.", 90, 2, 10);
        var algT1 = A(algarve, t1, "Apartamento T1 Vista Mar", "Quarto, sala, cozinha equipada e varanda com vista mar.", 144, 4, 8);
        var algT1Pa = A(algarve, t1, "Apartamento T1 com Pequeno-almoço", "O mesmo T1, com pequeno-almoço servido no restaurante.", 162, 4, 5);
        var algT2 = A(algarve, t2, "Apartamento T2 Familiar", "Dois quartos, duas casas de banho e cozinha completa.", 216, 6, 6);

        // Madeira
        var madEstudio = A(madeira, t0, "Estúdio Atlântico", "Estúdio moderno a 200 m do mar.", 102, 2, 8);
        var madT1 = A(madeira, t1, "Apartamento T1 Oceano", "T1 com varanda sobre o oceano e pequeno-almoço.", 175, 4, 6);
        var madT2 = A(madeira, t2, "Apartamento T2 Panorâmico", "T2 no último andar, com meia pensão incluída.", 287.5m, 6, 4);
        var madT2Obras = A(madeira, t2, "Apartamento T2 Premium (em breve)", "Em construção, só para consulta.", 325, 6, 0, reservavel: false);

        context.Alojamentos.AddRange(
            lisDuplo, lisTwin, lisSuperior, lisFamiliar, lisJunior, lisPresidencial, lisObras,
            porDuplo, porSuperior, porSuite, porPack,
            coiDuplo, coiTriplo, coiSuite, coiMondego,
            algEstudio, algT1, algT1Pa, algT2,
            madEstudio, madT1, madT2, madT2Obras);

        // Grava já os hotéis, categorias e alojamentos: as reservas dependem deles.
        await context.SaveChangesAsync();

        // ---------- Reservas ----------
        var hoje = DateOnly.FromDateTime(DateTime.Today);

        // Cria uma reserva com as suas linhas. O total é a soma de preço por noite x unidades x noites.
        // O preço por noite de cada linha é o preço do alojamento no momento da reserva.
        Reserva R(ApplicationUser cliente, Hotel hotel, int diasAteEntrada, int noites, string estado,
            int hospedes, string? observacoes, params (Alojamento alojamento, int quantidade)[] linhas)
        {
            var entrada = hoje.AddDays(diasAteEntrada);
            var reserva = new Reserva
            {
                cliente = cliente,
                hotel = hotel,
                // Feita há 1 a 5 dias, pela ordem em que são criadas.
                DataReserva = DateTime.UtcNow.AddDays(-1 - (context.Reservas.Local.Count % 5)),
                DataEntrada = entrada,
                DataSaida = entrada.AddDays(noites),
                NumHospedes = hospedes,
                Estado = estado,
                Observacoes = observacoes
            };

            foreach (var (alojamento, quantidade) in linhas)
            {
                reserva.Itens.Add(new ReservaItem
                {
                    alojamento = alojamento,
                    Quantidade = quantidade,
                    PrecoNoite = alojamento.Preco
                });
            }

            reserva.Total = reserva.Itens.Sum(i => i.Subtotal(noites));
            context.Reservas.Add(reserva);
            return reserva;
        }

        // Cria o pagamento (simulado) de uma reserva, pelo valor total. Um só por reserva.
        var nPagamentos = 0;
        void Paga(Reserva reserva, string estado, string metodo)
        {
            var pago = estado == EstadoPagamento.Pago || estado == EstadoPagamento.Reembolsado;
            reserva.pagamento = new Pagamento
            {
                Valor = reserva.Total,
                Metodo = metodo,
                Estado = estado,
                DataPagamento = pago ? reserva.DataReserva.AddMinutes(5) : null,
                Referencia = pago ? $"SIM-{reserva.DataReserva:yyyyMMdd}-{++nPagamentos:D5}" : null
            };
        }

        // 1. Pendente, por confirmar, com o pagamento por fazer.
        var r1 = R(ana, lisboa, 10, 3, EstadoReserva.Pendente, 2, "Chegada prevista ao fim da tarde.", (lisDuplo, 1));
        Paga(r1, EstadoPagamento.Pendente, MetodoPagamento.Cartao);

        // 2. Confirmada e paga, com o documento já enviado.
        var r2 = R(ana, porto, 30, 2, EstadoReserva.Confirmada, 2, "Aniversário de casamento.", (porSuite, 1));
        r2.DocumentoEnviadoEm = DateTime.UtcNow.AddDays(-1);
        Paga(r2, EstadoPagamento.Pago, MetodoPagamento.MbWay);

        // 3. Pendente, com duas unidades do mesmo alojamento (quatro pessoas).
        var r3 = R(bruno, coimbra, 5, 4, EstadoReserva.Pendente, 4, null, (coiDuplo, 2));
        Paga(r3, EstadoPagamento.Pendente, MetodoPagamento.Transferencia);

        // 4. Confirmada e paga, mas o documento ainda não foi enviado (para experimentar).
        var r4 = R(bruno, algarve, 45, 7, EstadoReserva.Confirmada, 5, "Viagem de família.", (algT2, 1));
        Paga(r4, EstadoPagamento.Pago, MetodoPagamento.Cartao);

        // 5. Rejeitada, com o motivo.
        var r5 = R(ana, madeira, 20, 3, EstadoReserva.Rejeitada, 3, null, (madT1, 1));
        r5.MotivoRejeicao = "Sem disponibilidade para as datas pedidas.";
        Paga(r5, EstadoPagamento.Falhado, MetodoPagamento.Cartao);

        // 6. Cancelada, com o pagamento reembolsado.
        var r6 = R(bruno, lisboa, 60, 2, EstadoReserva.Cancelada, 3, null, (lisJunior, 1));
        Paga(r6, EstadoPagamento.Reembolsado, MetodoPagamento.Cartao);

        // 7 e 8. Conflito de propósito: a Suite Presidencial só tem uma unidade.
        // A reserva 7 já está confirmada; a 8 pede datas que se sobrepõem.
        // Ao tentar confirmar a 8, a aplicação recusa: sem unidades livres.
        var r7 = R(bruno, lisboa, 12, 3, EstadoReserva.Confirmada, 2, "Pedido de flores no quarto.", (lisPresidencial, 1));
        Paga(r7, EstadoPagamento.Pago, MetodoPagamento.Transferencia);
        var r8 = R(ana, lisboa, 13, 2, EstadoReserva.Pendente, 2, null, (lisPresidencial, 1));
        Paga(r8, EstadoPagamento.Pendente, MetodoPagamento.MbWay);

        // 9. Uma estadia que já passou (histórico), com duas linhas.
        var r9 = R(ana, coimbra, -20, 2, EstadoReserva.Confirmada, 5, null, (coiSuite, 1), (coiDuplo, 1));
        r9.DocumentoEnviadoEm = DateTime.UtcNow.AddDays(-25);
        Paga(r9, EstadoPagamento.Pago, MetodoPagamento.Cartao);

        // Um só SaveChangesAsync: grava as reservas, as linhas e o pagamento de cada uma, pela ordem certa.
        await context.SaveChangesAsync();
    }
}
