namespace cnis_console.Model
{
    public class RelacaoPrevidenciaria
    {
        public string Sequencia { get; set; } = string.Empty;
        public string Nit { get; set; } = string.Empty;
        public string CodigoEmpresa { get; set; } = string.Empty;
        public string OrigemVinculo { get; set; } = string.Empty;
        public string DataInicio { get; set; } = string.Empty;
        public string DataFim { get; set; } = string.Empty;
        public string TipoFiliadoVinculo { get; set; } = string.Empty;
        public string UltimaRemuneracao { get; set; } = string.Empty;
        public string Indicadores { get; set; } = string.Empty;
        public List<Remuneracao> Remuneracoes { get; set; }
        public List<Contribuicao> Contribuicoes { get; set; }

        public RelacaoPrevidenciaria()
        {
            Remuneracoes = new List<Remuneracao>();
            Contribuicoes = new List<Contribuicao>();
        }
    }
}
