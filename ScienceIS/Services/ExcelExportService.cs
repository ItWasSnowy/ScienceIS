using ClosedXML.Excel;
using ScienceIS.Models;
using ScienceIS.Models.ViewModels;

namespace ScienceIS.Services
{
    public class ExcelExportService
    {
        public byte[] ExportEmployeeReport(EmployeeReportViewModel model)
        {
            using var workbook = new XLWorkbook();
            var sheet = workbook.Worksheets.Add("По сотруднику");

            sheet.Cell(1, 1).Value = "Отчёт по сотруднику";
            sheet.Cell(2, 1).Value = "Сотрудник";
            sheet.Cell(2, 2).Value = model.Employee.FullName;
            sheet.Cell(3, 1).Value = "Должность";
            sheet.Cell(3, 2).Value = model.Employee.Position;
            sheet.Cell(4, 1).Value = "Количество публикаций";
            sheet.Cell(4, 2).Value = model.Publications.Count;

            var headerRow = 6;
            sheet.Cell(headerRow, 1).Value = "№";
            sheet.Cell(headerRow, 2).Value = "Название";
            sheet.Cell(headerRow, 3).Value = "Журнал";
            sheet.Cell(headerRow, 4).Value = "Год";
            sheet.Cell(headerRow, 5).Value = "Тип";
            sheet.Cell(headerRow, 6).Value = "Соавторы";
            sheet.Cell(headerRow, 7).Value = "DOI";

            for (var i = 0; i < model.Publications.Count; i++)
            {
                var publication = model.Publications[i];
                var row = headerRow + 1 + i;

                sheet.Cell(row, 1).Value = i + 1;
                sheet.Cell(row, 2).Value = publication.Title;
                sheet.Cell(row, 3).Value = publication.Journal?.Name ?? "—";
                sheet.Cell(row, 4).Value = publication.Year;
                sheet.Cell(row, 5).Value = GetPublicationTypeName(publication.Type);
                sheet.Cell(row, 6).Value = string.Join(", ", publication.PublicationAuthors
                    .OrderBy(pa => pa.Order)
                    .Select(pa => pa.Employee.FullName)
                    .Where(name => name != model.Employee.FullName));
                sheet.Cell(row, 7).Value = publication.DOI ?? string.Empty;
            }

            FormatWorkbook(sheet, headerRow, 7);
            return SaveWorkbook(workbook);
        }

        public byte[] ExportYearReport(YearReportViewModel model)
        {
            using var workbook = new XLWorkbook();
            var sheet = workbook.Worksheets.Add("По году");

            sheet.Cell(1, 1).Value = "Отчёт по году";
            sheet.Cell(2, 1).Value = "Год";
            sheet.Cell(2, 2).Value = model.Year;
            sheet.Cell(3, 1).Value = "Количество публикаций";
            sheet.Cell(3, 2).Value = model.Count;

            var headerRow = 5;
            sheet.Cell(headerRow, 1).Value = "№";
            sheet.Cell(headerRow, 2).Value = "Название";
            sheet.Cell(headerRow, 3).Value = "Авторы";
            sheet.Cell(headerRow, 4).Value = "Журнал";
            sheet.Cell(headerRow, 5).Value = "Тип";
            sheet.Cell(headerRow, 6).Value = "DOI";

            for (var i = 0; i < model.Publications.Count; i++)
            {
                var publication = model.Publications[i];
                var row = headerRow + 1 + i;

                sheet.Cell(row, 1).Value = i + 1;
                sheet.Cell(row, 2).Value = publication.Title;
                sheet.Cell(row, 3).Value = string.Join(", ", publication.PublicationAuthors
                    .OrderBy(pa => pa.Order)
                    .Select(pa => pa.Employee.FullName));
                sheet.Cell(row, 4).Value = publication.Journal?.Name ?? "—";
                sheet.Cell(row, 5).Value = GetPublicationTypeName(publication.Type);
                sheet.Cell(row, 6).Value = publication.DOI ?? string.Empty;
            }

            FormatWorkbook(sheet, headerRow, 6);
            return SaveWorkbook(workbook);
        }

        public byte[] ExportStatistics(StatisticsViewModel model)
        {
            using var workbook = new XLWorkbook();

            var summarySheet = workbook.Worksheets.Add("Сводка");
            summarySheet.Cell(1, 1).Value = "Общая статистика";
            summarySheet.Cell(3, 1).Value = "Всего публикаций";
            summarySheet.Cell(3, 2).Value = model.TotalPublications;
            summarySheet.Cell(4, 1).Value = "Всего сотрудников";
            summarySheet.Cell(4, 2).Value = model.TotalEmployees;
            summarySheet.Cell(5, 1).Value = "Всего журналов";
            summarySheet.Cell(5, 2).Value = model.TotalJournals;
            summarySheet.Cell(6, 1).Value = "Среднее публикаций на сотрудника";
            summarySheet.Cell(6, 2).Value = model.AvgPublicationsPerEmployee;
            summarySheet.Columns().AdjustToContents();

            var authorsSheet = workbook.Worksheets.Add("Топ авторов");
            FillSimpleTable(authorsSheet, "Топ авторов", new[] { "№", "Автор", "Публикаций" },
                model.TopAuthors.Select((item, index) => new object[] { index + 1, item.FullName, item.Count }).ToList());

            var yearsSheet = workbook.Worksheets.Add("По годам");
            FillSimpleTable(yearsSheet, "Динамика по годам", new[] { "Год", "Публикаций" },
                model.ByYear.Select(item => new object[] { item.Year, item.Count }).ToList());

            var typesSheet = workbook.Worksheets.Add("По типам");
            FillSimpleTable(typesSheet, "Распределение по типам", new[] { "Тип", "Публикаций" },
                model.ByType.Select(item => new object[] { item.TypeName, item.Count }).ToList());

            var journalsSheet = workbook.Worksheets.Add("Топ журналов");
            FillSimpleTable(journalsSheet, "Топ журналов", new[] { "Журнал", "Публикаций" },
                model.TopJournals.Select(item => new object[] { item.JournalName, item.Count }).ToList());

            return SaveWorkbook(workbook);
        }

        private static void FillSimpleTable(IXLWorksheet sheet, string title, string[] headers, List<object[]> rows)
        {
            sheet.Cell(1, 1).Value = title;
            var headerRow = 3;
            for (var i = 0; i < headers.Length; i++)
            {
                sheet.Cell(headerRow, i + 1).Value = headers[i];
            }

            for (var rowIndex = 0; rowIndex < rows.Count; rowIndex++)
            {
                for (var colIndex = 0; colIndex < rows[rowIndex].Length; colIndex++)
                {
                    sheet.Cell(headerRow + 1 + rowIndex, colIndex + 1).Value = rows[rowIndex][colIndex]?.ToString() ?? string.Empty;
                }
            }

            FormatWorkbook(sheet, headerRow, headers.Length);
        }

        private static void FormatWorkbook(IXLWorksheet sheet, int headerRow, int columnCount)
        {
            var titleRange = sheet.Range(1, 1, 1, columnCount);
            titleRange.Merge();
            titleRange.Style.Font.Bold = true;
            titleRange.Style.Font.FontSize = 16;
            titleRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#EEF2FF");
            titleRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            var headers = sheet.Range(headerRow, 1, headerRow, columnCount);
            headers.Style.Font.Bold = true;
            headers.Style.Fill.BackgroundColor = XLColor.FromHtml("#4F46E5");
            headers.Style.Font.FontColor = XLColor.White;
            headers.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            var usedRange = sheet.RangeUsed();
            if (usedRange != null)
            {
                usedRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                usedRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            }

            sheet.SheetView.FreezeRows(headerRow);
            sheet.Columns().AdjustToContents();
        }

        private static byte[] SaveWorkbook(XLWorkbook workbook)
        {
            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        private static string GetPublicationTypeName(PublicationType type)
        {
            return type switch
            {
                PublicationType.Article => "Статья",
                PublicationType.Monograph => "Монография",
                PublicationType.ConferenceAbstract => "Тезисы доклада",
                PublicationType.TextBook => "Учебное пособие",
                PublicationType.Patent => "Патент",
                _ => "Другое"
            };
        }
    }
}
