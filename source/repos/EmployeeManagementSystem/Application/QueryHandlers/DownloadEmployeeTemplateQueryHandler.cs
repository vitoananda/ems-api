namespace Application.QueryHandlers;

using Application.Queries.Employees;
using MediatR;
using OfficeOpenXml;

public class DownloadEmployeeTemplateQueryHandler : IRequestHandler<DownloadEmployeeTemplateQuery, TemplateFileDto>
{
    public Task<TemplateFileDto> Handle(DownloadEmployeeTemplateQuery request, CancellationToken cancellationToken)
    {
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

        using var package = new ExcelPackage();
        var worksheet = package.Workbook.Worksheets.Add("EmployeeTemplate");

        string[] headers = {
            "EmployeeCode", "EmployeeName", "BranchCode", "BranchName",
            "PositionCode", "PositionName", "ContractStartDate", "ContractEndDate"
        };

        for (int i = 0; i < headers.Length; i++)
        {
            worksheet.Cells[1, i + 1].Value = headers[i];
            worksheet.Cells[1, i + 1].Style.Font.Bold = true;
        }

        worksheet.Column(1).Width = 15;
        worksheet.Column(2).Width = 20;
        worksheet.Column(3).Width = 15;
        worksheet.Column(4).Width = 20;
        worksheet.Column(5).Width = 15;
        worksheet.Column(6).Width = 20;
        worksheet.Column(7).Width = 15;
        worksheet.Column(8).Width = 15;

        worksheet.Cells[2, 7].Style.Numberformat.Format = "yyyy-mm-dd";
        worksheet.Cells[2, 8].Style.Numberformat.Format = "yyyy-mm-dd";

        worksheet.Cells[2, 1].Value = "EMP001";
        worksheet.Cells[2, 2].Value = "John Doe";
        worksheet.Cells[2, 3].Value = "BR001";
        worksheet.Cells[2, 4].Value = "Main Branch";
        worksheet.Cells[2, 5].Value = "POS001";
        worksheet.Cells[2, 6].Value = "Manager";
        worksheet.Cells[2, 7].Value = DateTime.Now;
        worksheet.Cells[2, 8].Value = DateTime.Now.AddYears(1);

        var fileContent = package.GetAsByteArray();

        var result = new TemplateFileDto
        {
            Content = fileContent,
            FileName = "EmployeeImportTemplate.xlsx",
            ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
        };

        return Task.FromResult(result);
    }
}
