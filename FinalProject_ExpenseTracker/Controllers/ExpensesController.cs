using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FinalProject_ExpenseTracker.Application;
using FinalProject_ExpenseTracker.Domain;
using FinalProject_ExpenseTracker.Dtos;

namespace FinalProject_ExpenseTracker.Controllers;

// [Authorize] protects every endpoint in this controller:
// a request without a valid token gets 401 before any of this code runs.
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

    // The current user's Id, read from the token (the wristband).
    // It is never taken from the URL, so nobody can ask for someone else's data
    // just by changing a number.
    private int CurrentUserId()
    {
        return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }

    // GET api/expenses
    [HttpGet]
    public ActionResult<List<ExpenseDto>> GetAll()
    {
        List<ExpenseDto> result = _service.GetExpenses(CurrentUserId())
            .Select(ExpenseDto.FromExpense)
            .ToList();

        return Ok(result); // 200
    }

    // GET api/expenses/5
    [HttpGet("{id}")]
    public ActionResult<ExpenseDto> GetOne(int id)
    {
        Expense? expense = _service.GetExpense(CurrentUserId(), id);

        if (expense == null)
        {
            return NotFound(); // 404: missing, or it belongs to someone else
        }

        return Ok(ExpenseDto.FromExpense(expense)); // 200
    }

    // POST api/expenses
    [HttpPost]
    public ActionResult<ExpenseDto> Create(CreateExpenseDto dto)
    {
        // A broken DTO rule has already produced 400 before we get here.
        try
        {
            Expense expense = _service.AddExpense(CurrentUserId(), dto.Description, dto.Amount);

            return CreatedAtAction(
                nameof(GetOne),
                new { id = expense.Id },
                ExpenseDto.FromExpense(expense)); // 201
        }
        catch (ArgumentException ex)
        {
            // The domain rules (for example a description of only spaces).
            return BadRequest(new { message = ex.Message }); // 400
        }
    }

    // PUT api/expenses/5
    [HttpPut("{id}")]
    public ActionResult<ExpenseDto> Update(int id, UpdateExpenseDto dto)
    {
        try
        {
            Expense? expense = _service.UpdateExpense(CurrentUserId(), id, dto.Description, dto.Amount);

            if (expense == null)
            {
                return NotFound(); // 404
            }

            return Ok(ExpenseDto.FromExpense(expense)); // 200
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message }); // 400
        }
    }

    // DELETE api/expenses/5
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        bool deleted = _service.DeleteExpense(CurrentUserId(), id);

        if (!deleted)
        {
            return NotFound(); // 404
        }

        return NoContent(); // 204
    }
}
