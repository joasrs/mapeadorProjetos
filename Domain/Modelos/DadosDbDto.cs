using MapeadorProjetos.Domain.Enum;

namespace MapeadorProjetos.Domain.Modelos;

public class DadosDbDto
{
    public string? DiretorioMapear { get; set; }
    public List<DiretorioFavoritado>? DiretoriosFavoritados { get; set; }
    public List<string>? ArquivosIgnorar { get; set; }
    public List<ArquivosExtensoesProjeto>? ArquivosExtensoesProjetos { get; set; }
}

public class DiretorioFavoritado
{
    public string? SolucaoDotNet { get; set; }
    public string? SolucaoVsCode { get; set; }
}

public class ArquivosExtensoesProjeto
{
    public TipoProjetoEnum TipoProjeto { get; set; }
    public List<string>? ArquivosExtensoes { get; set; }
}
