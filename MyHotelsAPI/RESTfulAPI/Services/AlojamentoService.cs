using RESTfulAPI.DTOs;
using RESTfulAPI.Erros;
using RESTfulAPI.Mappers;
using RESTfulAPI.Repositories;

namespace RESTfulAPI.Services;

// As regras de negócio dos alojamentos: cumpre o IAlojamentoService.
// Precisa de três repositories: o dos alojamentos, e os dos hotéis e das categorias,
// para verificar que o hotel e a categoria escolhidos existem.
// A disponibilidade é a regra mais importante do catálogo: é a mesma conta que a
// Gestão de Hotéis faz ao confirmar uma reserva.
public class AlojamentoService(
    IAlojamentoRepository alojamentos,
    IHotelRepository hoteis,
    ICategoriaRepository categorias) : IAlojamentoService
{
    public async Task<List<AlojamentoDto>> GetAllAsync(FiltroAlojamentosDto filtro) =>
        (await alojamentos.GetAllAsync(filtro)).Select(a => a.ToDto()).ToList();

    public async Task<Resultado<AlojamentoDto>> GetByIdAsync(int id)
    {
        var alojamento = await alojamentos.GetByIdAsync(id);
        if (alojamento is null)
            return Resultado<AlojamentoDto>.NaoEncontrado(CodigosErro.AlojamentoNaoEncontrado, $"Não existe o alojamento {id}.");
        return Resultado<AlojamentoDto>.Ok(alojamento.ToDto());
    }

    public async Task<Resultado<AlojamentoDto>> GetDestaqueAsync()
    {
        var alojamento = await alojamentos.GetDestaqueAsync();
        if (alojamento is null)
            return Resultado<AlojamentoDto>.NaoEncontrado(CodigosErro.SemDestaque, "De momento não há alojamentos para reserva.");
        return Resultado<AlojamentoDto>.Ok(alojamento.ToDto());
    }

    public async Task<Resultado<DisponibilidadeDto>> GetDisponibilidadeAsync(int id, DateOnly? entrada, DateOnly? saida)
    {
        // 0. As duas datas têm de vir.
        if (entrada is null || saida is null)
            return Resultado<DisponibilidadeDto>.Invalido(CodigosErro.DatasInvalidas, "Indique a data de entrada e a data de saída (AAAA-MM-DD).");

        // 1. As datas: a saída tem de ser depois da entrada, e a entrada não pode ser no passado.
        //    (as mesmas regras da Reserva.Validate, na Gestão de Hotéis)
        if (saida <= entrada)
            return Resultado<DisponibilidadeDto>.Invalido(CodigosErro.DatasInvalidas, "A data de saída tem de ser depois da data de entrada.");
        if (entrada < DateOnly.FromDateTime(DateTime.Today))
            return Resultado<DisponibilidadeDto>.Invalido(CodigosErro.DatasInvalidas, "A data de entrada não pode ser no passado.");

        // 2. O alojamento existe (e está visível)?
        var alojamento = await alojamentos.GetByIdAsync(id);
        if (alojamento is null)
            return Resultado<DisponibilidadeDto>.NaoEncontrado(CodigosErro.AlojamentoNaoEncontrado, $"Não existe o alojamento {id}.");

        // 3. Está para reserva? Um alojamento "só para mostrar" não tem disponibilidade.
        if (!alojamento.ParaReserva)
            return Resultado<DisponibilidadeDto>.Conflito(CodigosErro.AlojamentoNaoReservavel, $"O alojamento \"{alojamento.Nome}\" não está disponível para reserva.");

        // 4. Livres = unidades do alojamento − unidades ocupadas por reservas confirmadas nessas datas.
        //    Math.Max(0, ...): se a Gestão baixou as unidades depois de confirmar reservas, nunca fica negativo.
        // .Value: depois do passo 0, já se sabe que as datas não são null.
        var ocupadas = await alojamentos.UnidadesOcupadasAsync(id, entrada.Value, saida.Value);
        var noites = saida.Value.DayNumber - entrada.Value.DayNumber;

        return Resultado<DisponibilidadeDto>.Ok(new DisponibilidadeDto
        {
            AlojamentoId = id,
            Entrada = entrada.Value,
            Saida = saida.Value,
            Noites = noites,
            Unidades = alojamento.Unidades,
            UnidadesLivres = Math.Max(0, alojamento.Unidades - ocupadas),
            PrecoNoite = alojamento.Preco,
            PrecoTotalUmaUnidade = alojamento.Preco * noites
        });
    }

    // Criar (POST). As validações dos campos já foram feitas pelo [ApiController] (no DTO);
    // aqui ficam as regras que precisam da base de dados.
    public async Task<Resultado<AlojamentoDto>> CreateAsync(CriarAlojamentoDto dto)
    {
        // "??": se a imagem não tiver erro (null), passa a verificar o hotel e a categoria.
        var erro = Imagens.Validar(dto.Imagem)
            ?? await VerificarReferenciasAsync(dto.HotelId, dto.CategoriaId);
        if (erro is not null)
            return Resultado<AlojamentoDto>.Invalido(erro.Codigo!, erro.Mensagem!);

        // Regra: o nome é único dentro do hotel (409).
        if (await alojamentos.NomeExisteAsync(dto.HotelId, dto.Nome))
            return Resultado<AlojamentoDto>.Conflito(CodigosErro.AlojamentoNomeRepetido, $"O hotel já tem um alojamento \"{dto.Nome.Trim()}\".");

        var alojamento = dto.ToEntity();               // Mapper: DTO → entidade (Id = 0)
        alojamento.UrlImagem = Imagens.NomeFicheiro("alojamento", alojamento.Imagem);
        if (!await alojamentos.AddAsync(alojamento))   // INSERT; o EF preenche alojamento.Id
            return Resultado<AlojamentoDto>.Conflito(CodigosErro.GravacaoRecusada, "A base de dados recusou o alojamento.");

        // Ler outra vez, com o hotel e a categoria (os Include), para o DTO os ter com o nome.
        // soVisiveis: false, para devolver também um alojamento criado inativo.
        var criado = await alojamentos.GetByIdAsync(alojamento.Id, soVisiveis: false);
        return Resultado<AlojamentoDto>.Ok(criado!.ToDto());
    }

    // Alterar (PUT): procurar, verificar, converter, gravar.
    public async Task<Resultado> UpdateAsync(int id, AtualizarAlojamentoDto dto)
    {
        var alojamento = await alojamentos.GetParaAlterarAsync(id);
        if (alojamento is null)
            return Resultado.NaoEncontrado(CodigosErro.AlojamentoNaoEncontrado, $"Não existe o alojamento {id}.");

        var erro = Imagens.Validar(dto.Imagem)
            ?? await VerificarReferenciasAsync(dto.HotelId, dto.CategoriaId);
        if (erro is not null)
            return erro;

        if (await alojamentos.NomeExisteAsync(dto.HotelId, dto.Nome, excetoId: id))
            return Resultado.Conflito(CodigosErro.AlojamentoNomeRepetido, $"O hotel já tem outro alojamento \"{dto.Nome.Trim()}\".");

        dto.AplicarEm(alojamento);
        alojamento.UrlImagem = Imagens.NomeFicheiro("alojamento", alojamento.Imagem);
        if (!await alojamentos.UpdateAsync(alojamento))
            return Resultado.Conflito(CodigosErro.GravacaoRecusada, "A base de dados recusou a alteração.");
        return Resultado.Ok();
    }

    // Apagar (DELETE).
    public async Task<Resultado> DeleteAsync(int id)
    {
        var alojamento = await alojamentos.GetParaAlterarAsync(id);
        if (alojamento is null)
            return Resultado.NaoEncontrado(CodigosErro.AlojamentoNaoEncontrado, $"Não existe o alojamento {id}.");

        // Regra do enunciado: apagar "fisicamente" só se não houver reservas deste alojamento.
        if (await alojamentos.TemReservasAsync(id))
            return Resultado.Conflito(CodigosErro.AlojamentoComReservas, "O alojamento tem reservas. Desative-o (PUT com \"ativo\": false) em vez de o apagar.");

        if (!await alojamentos.DeleteAsync(alojamento))
            return Resultado.Conflito(CodigosErro.GravacaoRecusada, "A base de dados recusou apagar o alojamento.");
        return Resultado.Ok();
    }

    // O hotel e a categoria têm de existir (ativos ou não: a Gestão também deixa criar
    // um alojamento num hotel inativo). Devolve o erro (um Resultado Invalido), ou null.
    private async Task<Resultado?> VerificarReferenciasAsync(int hotelId, int categoriaId)
    {
        if (!await hoteis.ExisteAsync(hotelId, soAtivos: false))
            return Resultado.Invalido(CodigosErro.HotelInexistente, $"O hotel {hotelId} não existe.");
        if (!await categorias.ExisteAsync(categoriaId))
            return Resultado.Invalido(CodigosErro.CategoriaInexistente, $"A categoria {categoriaId} não existe.");
        return null;
    }
}
