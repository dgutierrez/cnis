using cnis_console.Model;
using cnis_console.Utils;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using iText.Kernel.Pdf.Canvas.Parser.Listener;
using System.Runtime.Serialization.Formatters;
using System.Text.Json;
using System.Text.RegularExpressions;

// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

Console.WriteLine("=== Extrator de Texto de PDF ===\n");

// Solicita o caminho do arquivo PDF
Console.Write("Digite o caminho completo do arquivo PDF: ");
string? pdfPath = @"D:\Projetos\Lawrana\CNIS_docs\CNIS - Admilson Cruz.pdf";
    //Console.ReadLine();

if (string.IsNullOrWhiteSpace(pdfPath))
{
    Console.WriteLine("Erro: Caminho do arquivo não pode ser vazio.");
    return;
}

if (!File.Exists(pdfPath))
{
    Console.WriteLine($"Erro: Arquivo não encontrado: {pdfPath}");
    return;
}

try
{
    Console.WriteLine($"\nProcessando arquivo: {pdfPath}");
    
    // Extrai o texto do PDF
    string extractedText = ExtractTextFromPdf(pdfPath);
    
    // Exibe o texto extraído
    Console.WriteLine("\n=== TEXTO EXTRAÍDO ===\n");
    Console.WriteLine(extractedText);
    
    // Pergunta se deseja salvar em arquivo
    Console.Write("\n\nDeseja salvar o texto em um arquivo? (S/N): ");
    string? saveOption = Console.ReadLine()?.ToUpper();
    
    if (saveOption == "S")
    {
        string outputPath = Path.ChangeExtension(pdfPath, ".txt");
        File.WriteAllText(outputPath, extractedText);
        Console.WriteLine($"\nTexto salvo em: {outputPath}");
    }
    
    Regex descartePagina = new Regex(CnisPatterns.RemovePagina);
    string textoTratado = descartePagina.Replace(extractedText, "\n");

    Regex descarteData = new Regex(CnisPatterns.RemoveData);
    textoTratado = descarteData.Replace(textoTratado, "\n");

    Regex descarteCabSecao = new Regex(CnisPatterns.RemoveCabSecao);
    textoTratado = descarteCabSecao.Replace(textoTratado, "\n");

    Regex descarteCabRemuneracao = new Regex(CnisPatterns.RemoveCabSecao);
    textoTratado = descarteCabRemuneracao.Replace(textoTratado, "\n");

    CnisModel model = new CnisModel();
    Regex regexFiliado = new Regex(CnisPatterns.Filiado);
    var matchFiliado = regexFiliado.Match(textoTratado);

    if (matchFiliado.Success)
    {
        model.Cpf = matchFiliado.Groups["cpf"].Value.Trim();
        model.Nit = matchFiliado.Groups["nit"].Value.Trim();    
        model.Nome = matchFiliado.Groups["nome"].Value.Trim();
        model.DataNascimento = matchFiliado.Groups["nascimento"].Value.Trim();
        model.NomeMae = matchFiliado.Groups["mae"].Value.Trim();
    }

    var matchesPrev = Regex.Matches(textoTratado, CnisPatterns.Previdencia);

    foreach (Match matchPrev in matchesPrev)
    {
        var relPrev = new RelacaoPrevidenciaria
        {
            Sequencia = matchPrev.Groups["sequencia"].Value.Trim(),
            CodigoEmpresa = matchPrev.Groups["codigo_empresa"].Value.Trim(),
            OrigemVinculo = matchPrev.Groups["origem_vinculo"].Value.Trim(),
            TipoFiliadoVinculo = matchPrev.Groups["tipo_filiado_vinculo"].Value.Trim(),
            DataInicio = matchPrev.Groups["data_inicio"].Value.Trim(),
            DataFim = matchPrev.Groups["data_fim"].Value.Trim(),
            UltimaRemuneracao = matchPrev.Groups["ultima_remuneracao"].Value.Trim(),
            Indicadores = matchPrev.Groups["indicador"].Value.Trim(),
            Nit = matchPrev.Groups["nit"].Value.Trim()
        };

        model.RelacoesPrevidenciarias.Add(relPrev);

        string textoPrev = matchPrev.Value;

        var isRemuneracao = Regex.IsMatch(textoPrev, CnisPatterns.ehRemuneracao);
        var isContribuicao = Regex.IsMatch(textoPrev, CnisPatterns.ehContribuicao);

        MatchCollection valoresContribuicaoRemuneracao = null;

        if (isRemuneracao)
        {
            valoresContribuicaoRemuneracao = Regex.Matches(textoPrev, CnisPatterns.Remuneracao);

            if (valoresContribuicaoRemuneracao == null)
                continue;

            foreach (Match matchRem in valoresContribuicaoRemuneracao)
            {
                var remuneracao = new Remuneracao
                {
                    Competencia = matchRem.Groups["competencia"].Value.Trim(),
                    Valor = matchRem.Groups["valor"].Value.Trim(),
                    Indicadores = matchRem.Groups["indicador"].Value.Trim()
                };

                if (remuneracao.Indicadores == "INSS" || remuneracao.Indicadores == "Rela")
                {
                    remuneracao.Indicadores = string.Empty;
                }

                relPrev.Remuneracoes.Add(remuneracao);
            }
        }
        else if (isContribuicao)
        {
            valoresContribuicaoRemuneracao = Regex.Matches(textoPrev, CnisPatterns.Contribuicao);

            if (valoresContribuicaoRemuneracao == null)
                continue;

            foreach (Match matchRem in valoresContribuicaoRemuneracao)
            {
                var contribuicao = new Contribuicao
                {
                    Competencia = matchRem.Groups["competencia"].Value.Trim(),
                    Valor = matchRem.Groups["valor"].Value.Trim(),
                    DataPagamento = matchRem.Groups["data_pagamento"].Value.Trim(),
                    Salario = matchRem.Groups["salario"].Value.Trim(),
                    Indicadores = matchRem.Groups["indicador"].Value.Trim()
                };

                if (contribuicao.Indicadores == "INSS" || contribuicao.Indicadores == "Rela")
                {
                    contribuicao.Indicadores = string.Empty;
                }

                relPrev.Contribuicoes.Add(contribuicao);
            }
        }
        else
        {
            Console.WriteLine("Tipo de dados não identificado na relação previdenciária.");
        }

        
    }

    string outputPath2 = Path.ChangeExtension(pdfPath, ".json");
    File.WriteAllText(outputPath2, JsonSerializer.Serialize(model));
    Console.WriteLine($"\nTexto salvo em: {outputPath2}");


    Console.WriteLine("\n=== Processo concluído com sucesso! ===");
}
catch (Exception ex)
{
    Console.WriteLine($"\nErro ao processar o PDF: {ex.Message}");
}

static string ExtractTextFromPdf(string pdfPath)
{
    using PdfReader pdfReader = new PdfReader(pdfPath);
    using PdfDocument pdfDocument = new PdfDocument(pdfReader);
    
    int numberOfPages = pdfDocument.GetNumberOfPages();
    Console.WriteLine($"Total de páginas: {numberOfPages}\n");
    
    var textBuilder = new System.Text.StringBuilder();
    
    for (int i = 1; i <= numberOfPages; i++)
    {
        Console.Write($"Processando página {i}/{numberOfPages}... ");
        
        var page = pdfDocument.GetPage(i);
        var strategy = new SimpleTextExtractionStrategy();
        string pageText = PdfTextExtractor.GetTextFromPage(page, strategy);
        
        //textBuilder.AppendLine($"========== PÁGINA {i} ==========");
        textBuilder.AppendLine(pageText);
        textBuilder.AppendLine();
        
        Console.WriteLine("OK");
    }
    
    return textBuilder.ToString();
}
