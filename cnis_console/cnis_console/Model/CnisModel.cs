namespace cnis_console.Model
{
    public class CnisModel
    {
        public string Nit { get; set; } = string.Empty;
        public string Cpf { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;
        public string DataNascimento { get; set; } = string.Empty;
        public string NomeMae { get; set; } = string.Empty;
        public List<RelacaoPrevidenciaria> RelacoesPrevidenciarias { get; set; }

        public CnisModel()
        {
            RelacoesPrevidenciarias = new List<RelacaoPrevidenciaria>();
        }
    }
}
