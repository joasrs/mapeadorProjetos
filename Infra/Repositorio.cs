using MapeadorProjetos.Domain.Modelos;
using Newtonsoft.Json;

namespace MapeadorProjetos.Infra
{
    public static class Repositorio
    {
        private static readonly string _arquivoDb = Path.Join(Environment.CurrentDirectory, "db.json");

        public static DadosDbDto? ObterDadosDb()
        {
            try
            {
                if (File.Exists(_arquivoDb))
                {
                    var text = File.ReadAllText(_arquivoDb);
                    return JsonConvert.DeserializeObject<DadosDbDto>(text);
                }

                File.Create(_arquivoDb);

                return new DadosDbDto();
            }
            catch (Exception)
            {
                return null;
            }
        }

        public static bool SalvarDadosDb(DadosDbDto? dadosDb)
        {
            try
            {
                if (File.Exists(_arquivoDb))
                {
                    var objectString = JsonConvert.SerializeObject(dadosDb);
                    if (!string.IsNullOrWhiteSpace(objectString))
                    {
                        File.WriteAllText(_arquivoDb, objectString);
                        return true;
                    }
                }

                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
