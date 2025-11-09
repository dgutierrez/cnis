namespace cnis_console.Utils
{
    public class CnisPatterns
    {
        public const string RemoveData = @"\n\d{2}/\d{2}/\d{4} \d{2}:\d{2}:\d{2}\n";
        public const string RemovePagina = @"\nPágina \d+ de \d+\n";
        public const string RemoveCabSecao = @"\nCódigo Emp. Origem do Vínculo Tipo Filiado no Vínculo Data Início Data Fim Últ. Remun. Indicadores Seq. NIT\n";
        public const string RemoveCabRemuneracoes = @"\nCompetência Remuneração Indicadores Competência Remuneração Indicadores Competência Remuneração Indicadores\n";
        public const string RemoveRodape = @"O INSS poderá rever a qualquer tempo as informações constantes deste extrato, conforme art. \d+, § \d+° do Decreto \d+.\d+/\d+.";
        public const string RemoveRelacoesPrev = @"\nRelações Previdenciárias";

        public const string Filiado = @"\nNIT:\s+(?<nit>\d+\.\d+\.\d+\-\d+)\s+CPF:\s+(?<cpf>\d+\.\d+\.\d+\-\d+)\s+Nome:\s+(?<nome>.+?(?=[\r\n]))[\r\n]Data de nascimento:\s+(?<nascimento>\d{2}/\d{2}/\d{4})\s+Nome da m.e:\s+(?<mae>.+?(?=[\r\n]))";
        public const string Previdencia = @"\n(?s)(?<sequencia>\d+)\s*(?<codigo_empresa>\d+\.\d+\.\d+(/\d+(\-\d+)?)?)?\s*(?<origem_vinculo>[A-Z\s\.\-\/]+?(?=\s[A-Z][a-z]))?\s*(?<tipo_filiado_vinculo>([A-Z][a-z ]+)+)\s*(?<data_inicio>\d{2}/\d{2}/\d{4})\s*(?<data_fim>\d{2}/\d{2}/\d{4})?\s*(?<ultima_remuneracao>\d{2}/\d{4})?(?<indicador>[A-Z \-]+)?\s*(?<nit>\d+\.\d+\.\d+\-\d+).*?(?=(\n(?s)\d+\s*(\d+\.\d+\.\d+(/\d+(\-\d+)?)?)?\s*([A-Z\s\.\-\/]+?(?=\s[A-Z][a-z]))?\s*(([A-Z][a-z ]+)+)\s*(\d{2}/\d{2}/\d{4})\s*(\d{2}/\d{2}/\d{4})?\s*(\d{2}/\d{4})?([A-Z \-]+)?\s*(\d+\.\d+\.\d+\-\d+)|Legenda de Indicadores))";
        public const string Remuneracao = @"(?<competencia>\d{2}/\d{4})\s+(?<valor>[\d\.]+,\d{2})\s*(?<indicador>[A-Za-z]+)?";
        public const string Contribuicao = @"\n(?<competencia>\d{2}/\d{4})\s+(?<data_pagamento>\d{2}/\d{2}/\d{4})\s+(?<valor>[\d\.]+,\d{2})\s+(?<salario>[\d\.]+,\d{2})\s*(?<indicador>[A-Z]+)?";

        public const string ehRemuneracao = @"Competência Remuneração Indicadores Competência Remuneração Indicadores Competência Remuneração Indicadores\s+Remunerações";
        public const string ehContribuicao = @"Competência Data Pgto. Salário Contribuição Indicadores Competência Data Pgto. Indicadores Salário Contribuição Contribuição Contribuição\s+Contribuições";
    }
}
