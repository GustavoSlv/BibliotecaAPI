using BibliotecaAPI.Dtos.AutorDto;
using BibliotecaAPI.Dtos.LivroDto;
using ClosedXML.Excel;

namespace BibliotecaAPI.Services
{
    public class ExcelService
    {
        public byte[] GerarExcelLivros(List<LivroReadDto> livros)
        {
            using var workbook = new XLWorkbook();

            // Criar planilha
            var planilha = workbook.Worksheets.Add("Livros");

            // Cabeçalho
            planilha.Cell(1, 1).Value = "ID";
            planilha.Cell(1, 2).Value = "Título";
            planilha.Cell(1, 3).Value = "ISBN";
            planilha.Cell(1, 4).Value = "Ano";
            planilha.Cell(1, 5).Value = "Autor";

            // Preencher os dados
            int linha = 2;

            foreach (var livro in livros)
            {
                planilha.Cell(linha, 1).Value = livro.Id;
                planilha.Cell(linha, 2).Value = livro.Titulo;
                planilha.Cell(linha, 3).Value = livro.ISBN;
                planilha.Cell(linha, 4).Value = livro.AnoPublicacao;
                planilha.Cell(linha, 5).Value =
                    livro.Autor?.Nome ?? "Não informado";

                linha++;
            }

            // Estilizar cabeçalho
            var cabecalho = planilha.Range("A1:E1");

            cabecalho.Style.Font.Bold = true;
            cabecalho.Style.Fill.BackgroundColor =
                XLColor.DarkBlue;
            cabecalho.Style.Font.FontColor = XLColor.White;

            // Ajustar colunas
            planilha.Columns().AdjustToContents();

            // Criar arquivo em memória
            using var stream = new MemoryStream();

            workbook.SaveAs(stream);

            return stream.ToArray();
        }






        public byte[] GerarExcelAutores(List<AutorReadDto> autores)
        {
            using var workbook = new XLWorkbook();

            // Criar planilha
            var planilha = workbook.Worksheets.Add("Autores");

            // Cabeçalho
            planilha.Cell(1, 1).Value = "ID";
            planilha.Cell(1, 2).Value = "Nome";

            // Preencher os dados
            int linha = 2;

            foreach (var autor in autores)
            {
                planilha.Cell(linha, 1).Value = autor.Id;
                planilha.Cell(linha, 2).Value = autor.Nome;
                linha++;
            }

            // Estilizar cabeçalho
            var cabecalho = planilha.Range("A1:B1");

            cabecalho.Style.Font.Bold = true;
            cabecalho.Style.Fill.BackgroundColor =
                XLColor.DarkBlue;
            cabecalho.Style.Font.FontColor = XLColor.White;

            // Ajustar colunas
            planilha.Columns().AdjustToContents();

            // Criar arquivo em memória
            using var stream = new MemoryStream();

            workbook.SaveAs(stream);

            return stream.ToArray();
        }
    }
}
