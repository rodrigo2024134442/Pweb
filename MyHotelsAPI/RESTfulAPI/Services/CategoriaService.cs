using RESTfulAPI.DTOs;
using RESTfulAPI.Erros;
using RESTfulAPI.Mappers;
using RESTfulAPI.Repositories;

namespace RESTfulAPI.Services;

// As regras de negócio das categorias: o mesmo desenho do CategoriaService da ficha 6.
public class CategoriaService(ICategoriaRepository categorias, IAlojamentoRepository alojamentos) : ICategoriaService
{
    public async Task<List<CategoriaDto>> GetAllAsync() =>
        (await categorias.GetAllAsync()).Select(c => c.ToDto()).ToList();

    public async Task<Resultado<CategoriaDto>> GetByIdAsync(int id)
    {
        var categoria = await categorias.GetByIdAsync(id);
        if (categoria is null)
            return Resultado<CategoriaDto>.NaoEncontrado(CodigosErro.CategoriaNaoEncontrada, $"Não existe a categoria {id}.");
        return Resultado<CategoriaDto>.Ok(categoria.ToDto());
    }

    public async Task<Resultado<List<AlojamentoDto>>> GetAlojamentosAsync(int id)
    {
        if (!await categorias.ExisteAsync(id))
            return Resultado<List<AlojamentoDto>>.NaoEncontrado(CodigosErro.CategoriaNaoEncontrada, $"Não existe a categoria {id}.");

        var lista = await alojamentos.GetAllAsync(new FiltroAlojamentosDto { CategoriaId = id });
        return Resultado<List<AlojamentoDto>>.Ok(lista.Select(a => a.ToDto()).ToList());
    }

    public async Task<Resultado<CategoriaDto>> CreateAsync(CriarCategoriaDto dto)
    {
        var erroImagem = Imagens.Validar(dto.Imagem);
        if (erroImagem is not null)
            return Resultado<CategoriaDto>.Invalido(erroImagem.Codigo!, erroImagem.Mensagem!);

        if (await categorias.NomeExisteAsync(dto.Nome))
            return Resultado<CategoriaDto>.Conflito(CodigosErro.CategoriaNomeRepetido, $"Já existe uma categoria \"{dto.Nome.Trim()}\".");

        var categoria = dto.ToEntity();
        categoria.UrlImagem = Imagens.NomeFicheiro("categoria", categoria.Imagem);
        if (!await categorias.AddAsync(categoria))
            return Resultado<CategoriaDto>.Conflito(CodigosErro.GravacaoRecusada, "A base de dados recusou a categoria.");
        return Resultado<CategoriaDto>.Ok(categoria.ToDto());
    }

    public async Task<Resultado> UpdateAsync(int id, AtualizarCategoriaDto dto)
    {
        var categoria = await categorias.GetByIdAsync(id);
        if (categoria is null)
            return Resultado.NaoEncontrado(CodigosErro.CategoriaNaoEncontrada, $"Não existe a categoria {id}.");

        var erroImagem = Imagens.Validar(dto.Imagem);
        if (erroImagem is not null)
            return erroImagem;

        if (await categorias.NomeExisteAsync(dto.Nome, excetoId: id))
            return Resultado.Conflito(CodigosErro.CategoriaNomeRepetido, $"Já existe outra categoria \"{dto.Nome.Trim()}\".");

        dto.AplicarEm(categoria);
        categoria.UrlImagem = Imagens.NomeFicheiro("categoria", categoria.Imagem);
        if (!await categorias.UpdateAsync(categoria))
            return Resultado.Conflito(CodigosErro.GravacaoRecusada, "A base de dados recusou a alteração.");
        return Resultado.Ok();
    }

    public async Task<Resultado> DeleteAsync(int id)
    {
        var categoria = await categorias.GetByIdAsync(id);
        if (categoria is null)
            return Resultado.NaoEncontrado(CodigosErro.CategoriaNaoEncontrada, $"Não existe a categoria {id}.");

        // Regra: na base de dados a relação é Restrict (uma categoria com alojamentos não se apaga).
        // Assim a app recebe uma mensagem clara em vez de GRAVACAO_RECUSADA.
        if (await categorias.TemAlojamentosAsync(id))
            return Resultado.Conflito(CodigosErro.CategoriaComAlojamentos, "A categoria tem alojamentos. Mude-os de categoria, ou apague-os, primeiro.");

        if (!await categorias.DeleteAsync(categoria))
            return Resultado.Conflito(CodigosErro.GravacaoRecusada, "A base de dados recusou apagar a categoria.");
        return Resultado.Ok();
    }
}
