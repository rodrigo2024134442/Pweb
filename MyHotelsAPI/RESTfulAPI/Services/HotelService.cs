using RESTfulAPI.DTOs;
using RESTfulAPI.Erros;
using RESTfulAPI.Mappers;
using RESTfulAPI.Repositories;

namespace RESTfulAPI.Services;

// As regras de negócio dos hotéis. Fica entre o Controller (DTOs) e o Repository (entidades).
// Precisa também do IAlojamentoRepository, para o sub-recurso /api/hoteis/{id}/alojamentos.
// Cada método segue o mesmo desenho: procurar, verificar as regras, converter (Mapper), gravar, devolver.
public class HotelService(IHotelRepository hoteis, IAlojamentoRepository alojamentos) : IHotelService
{
    public async Task<List<HotelDto>> GetAllAsync(string? tipo, string? cidade, int? estrelas)
    {
        var lista = await hoteis.GetAllAsync(tipo, cidade, estrelas);
        // Select(h => h.ToDto()): converte cada entidade no seu DTO (o Mapper).
        return lista.Select(h => h.ToDto()).ToList();
    }

    public async Task<Resultado<HotelDto>> GetByIdAsync(int id)
    {
        var hotel = await hoteis.GetByIdAsync(id);
        if (hotel is null)
            return Resultado<HotelDto>.NaoEncontrado(CodigosErro.HotelNaoEncontrado, $"Não existe o hotel {id}.");
        return Resultado<HotelDto>.Ok(hotel.ToDto());
    }

    public async Task<Resultado<List<AlojamentoDto>>> GetAlojamentosAsync(int id)
    {
        // Primeiro: o hotel existe? Sem isto, um id errado dava 200 com a lista vazia,
        // e a app não sabia distinguir "hotel sem alojamentos" de "hotel que não existe".
        if (!await hoteis.ExisteAsync(id))
            return Resultado<List<AlojamentoDto>>.NaoEncontrado(CodigosErro.HotelNaoEncontrado, $"Não existe o hotel {id}.");

        // Reutiliza o filtro dos alojamentos, só com o hotel.
        var lista = await alojamentos.GetAllAsync(new FiltroAlojamentosDto { HotelId = id });
        return Resultado<List<AlojamentoDto>>.Ok(lista.Select(a => a.ToDto()).ToList());
    }

    // Criar (POST).
    public async Task<Resultado<HotelDto>> CreateAsync(CriarHotelDto dto)
    {
        // Regra: a imagem, se vier, tem de ser PNG, JPEG, GIF ou WebP, até 2 MB (400).
        // O "!" diz ao compilador que Codigo e Mensagem não são null (num erro, nunca são).
        var erroImagem = Imagens.Validar(dto.Imagem);
        if (erroImagem is not null)
            return Resultado<HotelDto>.Invalido(erroImagem.Codigo!, erroImagem.Mensagem!);

        // Regra: nomes únicos (409). A base de dados também o garante (índice único).
        if (await hoteis.NomeExisteAsync(dto.Nome))
            return Resultado<HotelDto>.Conflito(CodigosErro.HotelNomeRepetido, $"Já existe um hotel \"{dto.Nome.Trim()}\".");

        // Mapper: DTO → hotel novo, com a morada nova; Repository: os dois INSERT.
        var hotel = dto.ToEntity();
        hotel.UrlImagem = Imagens.NomeFicheiro("hotel", hotel.Imagem);
        if (!await hoteis.AddAsync(hotel))
            return Resultado<HotelDto>.Conflito(CodigosErro.GravacaoRecusada, "A base de dados recusou o hotel.");

        // O hotel já tem a morada (foi criado com ela): o ToDto não precisa de outra leitura.
        return Resultado<HotelDto>.Ok(hotel.ToDto());
    }

    // Alterar (PUT): procurar, verificar, converter, gravar.
    public async Task<Resultado> UpdateAsync(int id, AtualizarHotelDto dto)
    {
        var hotel = await hoteis.GetParaAlterarAsync(id);
        if (hotel is null)
            return Resultado.NaoEncontrado(CodigosErro.HotelNaoEncontrado, $"Não existe o hotel {id}.");

        var erroImagem = Imagens.Validar(dto.Imagem);
        if (erroImagem is not null)
            return erroImagem;

        if (await hoteis.NomeExisteAsync(dto.Nome, excetoId: id))
            return Resultado.Conflito(CodigosErro.HotelNomeRepetido, $"Já existe outro hotel \"{dto.Nome.Trim()}\".");

        dto.AplicarEm(hotel);                          // copia os campos (e a morada)
        hotel.UrlImagem = Imagens.NomeFicheiro("hotel", hotel.Imagem);
        if (!await hoteis.UpdateAsync(hotel))
            return Resultado.Conflito(CodigosErro.GravacaoRecusada, "A base de dados recusou a alteração.");
        return Resultado.Ok();
    }

    // Apagar (DELETE).
    public async Task<Resultado> DeleteAsync(int id)
    {
        var hotel = await hoteis.GetParaAlterarAsync(id);
        if (hotel is null)
            return Resultado.NaoEncontrado(CodigosErro.HotelNaoEncontrado, $"Não existe o hotel {id}.");

        // Regra (a mesma da Gestão de Hotéis): com alojamentos ou reservas, não se apaga.
        if (await hoteis.TemDependentesAsync(id))
            return Resultado.Conflito(CodigosErro.HotelComAlojamentos, "O hotel tem alojamentos ou reservas. Desative-o (PUT com \"ativo\": false) em vez de o apagar.");

        if (!await hoteis.DeleteAsync(hotel))
            return Resultado.Conflito(CodigosErro.GravacaoRecusada, "A base de dados recusou apagar o hotel.");
        return Resultado.Ok();
    }
}
