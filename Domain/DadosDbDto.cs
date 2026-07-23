namespace MapeadorProjetos.Domain
{
    public class DadosDbDto
    {
        public string? DiretorioMapear { get; set; }
        public List<DiretorioFavoritado>? DiretoriosFavoritados { get; set; }
    }

    public class DiretorioFavoritado
    {
        public string? SolucaoDotNet { get; set; }
        public string? SolucaoVsCode { get; set; }
    }
}
