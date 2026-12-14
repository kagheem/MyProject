using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FinalProject_ExpenseTracker.Application;
using FinalProject_ExpenseTracker.Domain;
using FinalProject_ExpenseTracker.Dtos;

namespace FinalProject_ExpenseTracker.Controllers;

[ApiController]
[Route("api/expenses")]
[Authorize]
public class ExpensesController : ControllerBase
{
    private readonly ExpenseService _service;

    public ExpensesController(ExpenseService service)
    {
        _service = service;
    }

    private int CurrentUserId()
    {
        return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }

    [HttpGet]
    public ActionResult<List<ExpenseDto>> GetAll(
        [FromQuery] int? categoryId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to)
    {
        try
        {
            List<ExpenseDto> result = _service.GetExpenses(CurrentUserId(), categoryId, from, to)
                .Select(ExpenseDto.FromExpense)
                .ToList();

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public ActionResult<ExpenseDto> GetOne(int id)
    {
        Expense? expense = _service.GetExpense(CurrentUserId(), id);

        if (expense == null)
        {
            return NotFound();
        }

        return Ok(ExpenseDto.FromExpense(expense));
    }

    [HttpPost]
    public ActionResult<ExpenseDto> Create(CreateExpenseDto dto)
    {
        try
        {
            Expense expense = _service.AddExpense(CurrentUserId(), dto.Description, dto.Amount, dto.Date, dto.CategoryId);

            return CreatedAtAction(
                nameof(GetOne),
                new { id = expense.Id },
                ExpenseDto.FromExpense(expense));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public ActionResult<ExpenseDto> Update(int id, UpdateExpenseDto dto)
    {
        try
        {
            Expense? expense = _service.UpdateExpense(CurrentUserId(), id, dto.Description, dto.Amount, dto.CategoryId);

            if (expense == null)
            {
                return NotFound();
            }

            return Ok(ExpenseDto.FromExpense(expense));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        bool deleted = _service.DeleteExpense(CurrentUserId(), id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}
