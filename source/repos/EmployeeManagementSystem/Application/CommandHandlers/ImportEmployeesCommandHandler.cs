namespace Application.CommandHandlers;

using Application.Commands.Employees;
using Domain.Entities;
using Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using System.ComponentModel;
using LicenseContext = OfficeOpenXml.LicenseContext;

public class ImportEmployeesCommandHandler : IRequestHandler<ImportEmployeesCommand, ImportResultDto>
{
    private readonly AppDbContext _context;
    private readonly string[] _expectedHeaders = {
        "EmployeeCode", "EmployeeName", "BranchCode", "BranchName",
        "PositionCode", "PositionName", "ContractStartDate", "ContractEndDate"
    };

    public ImportEmployeesCommandHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ImportResultDto> Handle(ImportEmployeesCommand request, CancellationToken cancellationToken)
    {
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        var result = new ImportResultDto();

        try
        {
            using var package = new ExcelPackage(request.FileStream);
            var worksheet = package.Workbook.Worksheets[0];

            if (!ValidateHeaders(worksheet))
            {
                result.Success = false;
                result.Message = "File format doesn't match the template. Please download the template and use it.";
                return result;
            }

            var employees = new List<Employee>();
            var rowCount = worksheet.Dimension.Rows;

            for (int row = 2; row <= rowCount; row++)
            {
                try
                {
                    var employee = ParseEmployeeFromRow(worksheet, row);
                    if (employee != null)
                    {
                        await EnsureBranchExists(employee.BranchCode, worksheet.Cells[row, 4].Value?.ToString());
                        await EnsurePositionExists(employee.PositionCode, worksheet.Cells[row, 6].Value?.ToString());
                        employees.Add(employee);
                    }
                }
                catch (Exception ex)
                {
                    result.Success = false;
                    result.Message = $"Error on row {row}: {ex.Message}";
                    return result;
                }
            }

            var duplicateCodes = employees
                .GroupBy(e => e.Code)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicateCodes.Any())
            {
                result.Success = false;
                result.Message = $"Found duplicate employee codes in your file: {string.Join(", ", duplicateCodes)}";
                return result;
            }

            var existingEmployeeCodes = await _context.Employees
                .Where(e => employees.Select(x => x.Code).Contains(e.Code))
                .Select(e => e.Code)
                .ToListAsync(cancellationToken);

            var newEmployees = employees
                .Where(e => !existingEmployeeCodes.Contains(e.Code))
                .ToList();

            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                if (newEmployees.Any())
                {
                    await _context.Employees.AddRangeAsync(newEmployees, cancellationToken);
                    await _context.SaveChangesAsync(cancellationToken);
                }

                await transaction.CommitAsync(cancellationToken);

                if (existingEmployeeCodes.Any() && newEmployees.Any())
                {
                    result.Success = true;
                    result.Message = $"Added {newEmployees.Count} employees. These codes already exist: {string.Join(", ", existingEmployeeCodes)}";
                    result.ImportedCount = newEmployees.Count;
                }
                else if (existingEmployeeCodes.Any())
                {
                    result.Success = true;
                    result.Message = $"No new employees added. All codes already exist: {string.Join(", ", existingEmployeeCodes)}";
                    result.ImportedCount = 0;
                }
                else
                {
                    result.Success = true;
                    result.Message = $"Added {employees.Count} employees";
                    result.ImportedCount = employees.Count;
                }
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken);
                result.Success = false;
                result.Message = $"Error saving to database: {ex.Message}";
            }
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.Message = $"Import failed: {ex.Message}";
        }

        return result;
    }

    private bool ValidateHeaders(ExcelWorksheet worksheet)
    {
        if (worksheet.Dimension == null) return false;

        for (int col = 1; col <= _expectedHeaders.Length; col++)
        {
            var header = worksheet.Cells[1, col].Value?.ToString()?.Trim();
            if (header != _expectedHeaders[col - 1])
                return false;
        }
        return true;
    }

    private Employee ParseEmployeeFromRow(ExcelWorksheet worksheet, int row)
    {
        var employeeCode = worksheet.Cells[row, 1].Value?.ToString();
        if (string.IsNullOrEmpty(employeeCode)) return null;

        return new Employee
        {
            Code = employeeCode,
            Name = worksheet.Cells[row, 2].Value?.ToString() ?? "",
            BranchCode = worksheet.Cells[row, 3].Value?.ToString() ?? "",
            PositionCode = worksheet.Cells[row, 5].Value?.ToString() ?? "",
            ContractStartDate = DateTime.FromOADate(double.Parse(worksheet.Cells[row, 7].Value?.ToString() ?? "0")),
            ContractEndDate = DateTime.FromOADate(double.Parse(worksheet.Cells[row, 8].Value?.ToString() ?? "0"))
        };
    }

    private async Task EnsureBranchExists(string code, string name)
    {
        if (string.IsNullOrEmpty(code)) return;

        var branch = await _context.Branches.FindAsync(code);
        if (branch == null)
        {
            branch = new Branch { Code = code, Name = name ?? code };
            await _context.Branches.AddAsync(branch);
            await _context.SaveChangesAsync();
        }
    }

    private async Task EnsurePositionExists(string code, string name)
    {
        if (string.IsNullOrEmpty(code)) return;

        var position = await _context.Positions.FindAsync(code);
        if (position == null)
        {
            position = new Position { Code = code, Name = name ?? code };
            await _context.Positions.AddAsync(position);
            await _context.SaveChangesAsync();
        }
    }
}