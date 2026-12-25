using Microsoft.EntityFrameworkCore;
using RESTfulAPI.Data;
using RESTfulAPI.DTOs;
using RESTfulAPI.Entities;

namespace RESTfulAPI.Repositories;

// O acesso à tabela Alojamentos (e à ReservaItens, para a disponibilidade e para o DELETE).
public class AlojamentoRepository(AppDbContext context) : IAlojamentoRepository
{
    // O ponto de partida das consultas de leitura: os alojamentos com o que o Mapper precisa.
    // É um IQueryable: ainda não foi à base de dados.
    private IQueryable<Alojamento> ComRelacoes() =>
        context.Alojamentos
            .AsNoTracking()
            .Include(a => a.hotel).ThenInclude(h => h.morada)   // JOIN Hoteis e Moradas
            .Include(a => a.categoria);                          // JOIN Categorias

    // Os visíveis aos clientes: o alojamento e o seu hotel ativos.
    private IQueryable<Alojamento> Visiveis() =>
        ComRelacoes().Where(a => a.Ativo && a.hotel.Ativo);

    public async Task<List<Alojamento>> GetAllAsync(FiltroAlojamentosDto filtro)
    {
        var consulta = Visiveis();

        // Cada filtro que vier junta um WHERE à consulta.
        if (filtro.HotelId is not null)
            consulta = consulta.Where(a => a.HotelId == filtro.HotelId);

        if (filtro.CategoriaId is not null)
            consulta = consulta.Where(a => a.CategoriaId == filtro.CategoriaId);

        if (!string.IsNullOrWhiteSpace(filtro.Cidade))
            consulta = consulta.Where(a => a.hotel.morada.Cidade == filtro.Cidade);

        if (filtro.Estrelas is not null)
            consulta = consulta.Where(a => a.hotel.Estrelas >= filtro.Estrelas);

        if (filtro.Reservavel is not null)
            consulta = consulta.Where(a => a.ParaReserva == filtro.Reservavel);

        // Contains passa a LIKE '%texto%' no SQL.
        if (!string.IsNullOrWhiteSpace(filtro.Pesquisa))
            consulta = consulta.Where(a => a.Nome!.Contains(filtro.Pesquisa) || a.Descricao!.Contains(filtro.Pesquisa));

        // Só aqui a consulta vai à base de dados.
        return await consulta.OrderBy(a => a.hotel.Nome).ThenBy(a => a.Nome).ToListAsync();
    }

    // soVisiveis = false: o POST usa-o para devolver o alojamento criado, mesmo que inativo.
    public Task<Alojamento?> GetByIdAsync(int id, bool soVisiveis = true) =>
        (soVisiveis ? Visiveis() : ComRelacoes()).FirstOrDefaultAsync(a => a.Id == id);

    // Com tracking e sem Include: o PUT só muda colunas do próprio alojamento.
    public Task<Alojamento?> GetParaAlterarAsync(int id) =>
        context.Alojamentos.FirstOrDefaultAsync(a => a.Id == id);

    // "Ao acaso": OrderBy(Guid.NewGuid()) passa a ORDER BY NEWID() no SQL Server,
    // que dá uma ordem diferente em cada pedido; fica o primeiro.
    public Task<Alojamento?> GetDestaqueAsync() =>
        Visiveis()
            .Where(a => a.ParaReserva && a.Unidades > 0)
            .OrderBy(a => Guid.NewGuid())
            .FirstOrDefaultAsync();

    // A mesma regra da Gestão de Hotéis (ReservasService.LivresAsync): duas estadias
    // sobrepõem-se se uma entra antes de a outra sair e sai depois de a outra entrar.
    // SUM das quantidades das linhas de reservas confirmadas; (int?) para o SUM de nada dar 0.
    public async Task<int> UnidadesOcupadasAsync(int alojamentoId, DateOnly entrada, DateOnly saida) =>
        await context.ReservaItens
            .Where(i => i.AlojamentoId == alojamentoId
                     && i.reserva.Estado == EstadoReserva.Confirmada
                     && i.reserva.DataEntrada < saida
                     && i.reserva.DataSaida > entrada)
            .SumAsync(i => (int?)i.Quantidade) ?? 0;

    // O nome é único dentro do hotel (o índice HotelId + Nome da base de dados).
    public Task<bool> NomeExisteAsync(int hotelId, string nome, int? excetoId = null) =>
        context.Alojamentos.AnyAsync(a => a.HotelId == hotelId && a.Nome == nome.Trim() && a.Id != excetoId);

    // A regra do enunciado: apagar "fisicamente" só se não houver reservas deste alojamento.
    public Task<bool> TemReservasAsync(int id) =>
        context.ReservaItens.AnyAsync(i => i.AlojamentoId == id);

    public async Task<bool> AddAsync(Alojamento alojamento)
    {
        context.Alojamentos.Add(alojamento);
        return await GravarAsync();
    }

    public Task<bool> UpdateAsync(Alojamento alojamento) => GravarAsync();

    public async Task<bool> DeleteAsync(Alojamento alojamento)
    {
        context.Alojamentos.Remove(alojamento);
        return await GravarAsync();
    }

    // Se a base de dados recusar a gravação (índice único, CHECK, chave estrangeira), devolve false.
    private async Task<bool> GravarAsync()
    {
        try
        {
            await context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException)
        {
            return false;
        }
    }
}
