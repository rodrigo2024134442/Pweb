namespace RESTfulAPI.Erros;

// Os códigos de erro da API: fazem parte do contrato com as apps frontend (MAUI e Blazor).
// A app decide o que fazer pelo código (que nunca muda); mostra ao utilizador o "detail" (que pode mudar).
// Exemplo: se receber "HOTEL_COM_ALOJAMENTOS", a app pode oferecer-se para mostrar os alojamentos.
// São constantes (const): escreve-se CodigosErro.HotelNomeRepetido, e um engano no nome
// dá erro de compilação, em vez de um texto errado que só se descobre na app.
public static class CodigosErro
{
    // Gerais: postos pelo ErrosApi quando o erro não traz um código mais específico.
    // 400: um ou mais campos não passaram nas validações (vem com "errors").
    public const string DadosInvalidos = "DADOS_INVALIDOS";
    // 400: o corpo do pedido nem sequer é JSON válido.
    public const string JsonInvalido = "JSON_INVALIDO";
    // 401: falta o login (secção 4 do guia).
    public const string NaoAutenticado = "NAO_AUTENTICADO";
    // 403: há login, mas sem permissão (secção 4 do guia).
    public const string SemPermissao = "SEM_PERMISSAO";
    // 404: o endereço não existe.
    public const string NaoEncontrado = "NAO_ENCONTRADO";
    // 405: o endereço existe, mas não aceita este verbo (por exemplo, PATCH).
    public const string MetodoNaoPermitido = "METODO_NAO_PERMITIDO";
    // 409: o pedido choca com os dados que já existem.
    public const string Conflito = "CONFLITO";
    // 415: o corpo não vem como JSON (falta o Content-Type: application/json).
    public const string FormatoNaoSuportado = "FORMATO_NAO_SUPORTADO";
    // Outro 4xx sem código próprio.
    public const string PedidoInvalido = "PEDIDO_INVALIDO";
    // 500: um erro inesperado (uma exceção). Os detalhes ficam só na consola da API.
    public const string ErroInterno = "ERRO_INTERNO";

    // Hotéis
    // 404: o hotel não existe (nos GET, também se estiver inativo: para a app, não existe).
    public const string HotelNaoEncontrado = "HOTEL_NAO_ENCONTRADO";
    // 409: já há um hotel com esse nome.
    public const string HotelNomeRepetido = "HOTEL_NOME_REPETIDO";
    // 409: não se apaga um hotel que tem alojamentos ou reservas (desativa-se).
    public const string HotelComAlojamentos = "HOTEL_COM_ALOJAMENTOS";
    // 400: um alojamento aponta para um hotel que não existe.
    public const string HotelInexistente = "HOTEL_INEXISTENTE";

    // Categorias (o mesmo raciocínio dos hotéis)
    public const string CategoriaNaoEncontrada = "CATEGORIA_NAO_ENCONTRADA";
    public const string CategoriaNomeRepetido = "CATEGORIA_NOME_REPETIDO";
    // 409: não se apaga uma categoria que tem alojamentos.
    public const string CategoriaComAlojamentos = "CATEGORIA_COM_ALOJAMENTOS";
    public const string CategoriaInexistente = "CATEGORIA_INEXISTENTE";

    // Alojamentos
    // 404: o alojamento não existe (nos GET, também se ele ou o seu hotel estiverem inativos).
    public const string AlojamentoNaoEncontrado = "ALOJAMENTO_NAO_ENCONTRADO";
    // 409: o hotel já tem um alojamento com esse nome.
    public const string AlojamentoNomeRepetido = "ALOJAMENTO_NOME_REPETIDO";
    // 409: não se apaga um alojamento com reservas (desativa-se).
    public const string AlojamentoComReservas = "ALOJAMENTO_COM_RESERVAS";
    // 404: não há nenhum alojamento reservável para pôr em destaque.
    public const string SemDestaque = "SEM_ALOJAMENTOS_EM_DESTAQUE";
    // 400: as datas da estadia não servem (saída antes da entrada, entrada no passado...).
    public const string DatasInvalidas = "DATAS_INVALIDAS";
    // 409: o alojamento existe, mas não está para reserva (só se mostra).
    public const string AlojamentoNaoReservavel = "ALOJAMENTO_NAO_RESERVAVEL";

    // Contas e sessões (secção 4 do guia)
    // 409: já há uma conta com esse email.
    public const string EmailRepetido = "EMAIL_REPETIDO";
    // 400: a palavra-passe não cumpre as regras do Identity.
    public const string PasswordFraca = "PASSWORD_FRACA";
    // 401: o email ou a palavra-passe não estão certos (não se diz qual dos dois).
    public const string CredenciaisInvalidas = "CREDENCIAIS_INVALIDAS";
    // 403: a palavra-passe está certa, mas a Gestão ainda não aprovou a conta.
    public const string ContaPendente = "CONTA_PENDENTE";
    // 403: a Gestão desativou a conta.
    public const string ContaInativa = "CONTA_INATIVA";
    // 401: o token de acesso passou do prazo: a app pede outro com o refresh token.
    public const string TokenExpirado = "TOKEN_EXPIRADO";
    // 401: o token não é nosso, ou foi alterado.
    public const string TokenInvalido = "TOKEN_INVALIDO";
    // 401: o refresh token já não vale: é preciso entrar outra vez.
    public const string SessaoExpirada = "SESSAO_EXPIRADA";

    // Reservas (secção 5 do guia)
    // 404: não existe, ou é de outro cliente (não se diz qual dos dois).
    public const string ReservaNaoEncontrada = "RESERVA_NAO_ENCONTRADA";
    // 400: o mesmo alojamento duas vezes, ou alojamentos de mais de um hotel.
    public const string ReservaInvalida = "RESERVA_INVALIDA";
    // 400: os hóspedes não cabem nos alojamentos escolhidos.
    public const string CapacidadeInsuficiente = "CAPACIDADE_INSUFICIENTE";
    // 409: não há unidades livres que cheguem nessas datas.
    public const string SemUnidades = "SEM_UNIDADES";
    // 409: a reserva já está paga, ou foi rejeitada ou cancelada.
    public const string ReservaNaoPagavel = "RESERVA_NAO_PAGAVEL";

    // Imagens (o campo "imagem" do POST e do PUT) e base de dados
    // 400: a imagem não é Base64 válido, ou não é uma imagem PNG, JPEG, GIF ou WebP.
    public const string ImagemInvalida = "IMAGEM_INVALIDA";
    // 400: a imagem tem mais de 2 MB.
    public const string ImagemDemasiadoGrande = "IMAGEM_DEMASIADO_GRANDE";
    // 409: a base de dados recusou a gravação (raro: dois pedidos ao mesmo tempo, por exemplo).
    public const string GravacaoRecusada = "GRAVACAO_RECUSADA";
}
