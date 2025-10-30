namespace Api.Controllers;

using Application.Commands.Employees;
using Application.Queries.Employees;
using MediatR;
using Microsoft.AspNetCore.Mvc;
[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
    private readonly IMediator _mediator;

    public EmployeesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
    [FromQuery] bool showExpiredOnly = false,
    [FromQuery] string searchTerm = "",
    [FromQuery] DateTime? startDateFrom = null,
    [FromQuery] DateTime? startDateTo = null,
    [FromQuery] DateTime? endDateFrom = null,
    [FromQuery] DateTime? endDateTo = null)
    {
        var query = new GetAllEmployeesQuery
        {
            ShowExpiredOnly = showExpiredOnly,
            SearchTerm = searchTerm,
            StartDateFrom = startDateFrom,
            StartDateTo = startDateTo,
            EndDateFrom = endDateFrom,
            EndDateTo = endDateTo
        };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("template")]
    public async Task<IActionResult> DownloadTemplate()
    {
        var query = new DownloadEmployeeTemplateQuery();
        var result = await _mediator.Send(query);

        return File(result.Content, result.ContentType, result.FileName);
    }

    [HttpPost("import")]
    public async Task<IActionResult> ImportExcel(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("File is required");

        using var stream = file.OpenReadStream();
        var command = new ImportEmployeesCommand { FileStream = stream };
        var result = await _mediator.Send(command);

        return Ok(result);
    }

    [HttpGet("{code}")]
    public async Task<IActionResult> GetById(string code)
    {
        var query = new GetEmployeeByCodeQuery { Code = code };
        var result = await _mediator.Send(query);

        if (result == null)
            return NotFound($"Employee with code {code} not found");

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateEmployeeCommand command)
    {
        var result = await _mediator.Send(command);

        if (result.Success)
            return Ok(result);
        else
            return BadRequest(result);
    }

    [HttpPut("{code}")]
    public async Task<IActionResult> Update(string code, [FromBody] UpdateEmployeeCommand command)
    {
        command.Code = code;

        var result = await _mediator.Send(command);

        if (result.Success)
            return Ok(result);
        else
            return BadRequest(result);
    }


    [HttpDelete("{code}")]
    public async Task<IActionResult> Delete(string code)
    {
        var command = new DeleteEmployeeCommand { Code = code };
        var result = await _mediator.Send(command);

        if (result.Success)
            return Ok(result);
        else
            return BadRequest(result);
    }
}
