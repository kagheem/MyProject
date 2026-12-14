using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FinalProject_ExpenseTracker.Application;
using FinalProject_ExpenseTracker.Domain;
using FinalProject_ExpenseTracker.Dtos;

namespace FinalProject_ExpenseTracker.Controllers;

[ApiController]
[Route("api/reports")]
[Authorize]
public class ReportsController : ControllerBase
{
    private readonly ExpenseService _service;

    public ReportsController(ExpenseService service)
    {
        _service = service;
    }

    private int CurrentUserId()
    {
        return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }

    [HttpGet("by-category")]
    public ActionResult<CategoryReportDto> ByCategory([FromQuery] DateTime? from, [FromQuery] DateTime? to)
    {
        try
        {
            List<CategoryTotal> lines = _service.GetCategoryReport(CurrentUserId(), from, to);

            CategoryReportDto report = new CategoryReportDto
            {
                From = from?.Date,
                To = to?.Date,
                GrandTotal = lines.Sum(l => l.Total),
                ExpenseCount = lines.Sum(l => l.Count),
                Categories = lines
            };

            return Ok(report);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
