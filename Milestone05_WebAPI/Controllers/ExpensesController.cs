using Microsoft.AspNetCore.Mvc;
using Milestone05_WebAPI.Application;
using Milestone05_WebAPI.Domain;
using Milestone05_WebAPI.Dtos;

namespace Milestone05_WebAPI.Controllers;

[ApiController]
[Route("api/users/{userId}/expenses")]
public class ExpensesController : ControllerBase
{
    private readonly ExpenseService _service;

    public ExpensesController(ExpenseService service)
    {
        _service = service;
    }

    // GET api/users/1/expenses
    [HttpGet]
    public ActionResult<List<ExpenseDto>> GetAll(int userId)
    {
        List<ExpenseDto> result = _service.GetExpenses(userId)
            .Select(ExpenseDto.FromExpense)
            .ToList();

        return Ok(result); // 200
    }

    // GET api/users/1/expenses/5
    [HttpGet("{id}")]
    public ActionResult<ExpenseDto> GetOne(int userId, int id)
    {
        Expense? expense = _service.GetExpense(userId, id);

        if (expense == null)
        {
            return NotFound(); // 404
        }

        return Ok(ExpenseDto.FromExpense(expense)); // 200
    }

    // POST api/users/1/expenses
    [HttpPost]
    public ActionResult<ExpenseDto> Create(int userId, CreateExpenseDto dto)
    {
        // A broken DTO rule has already produced 400 before we get here.
        Expense expense = _service.AddExpense(userId, dto.Description, dto.Amount);

        return CreatedAtAction(
            nameof(GetOne),
            new { userId, id = expense.Id },
            ExpenseDto.FromExpense(expense)); // 201
    }

    // PUT api/users/1/expenses/5
    [HttpPut("{id}")]
    public ActionResult<ExpenseDto> Update(int userId, int id, UpdateExpenseDto dto)
    {
        Expense? expense = _service.UpdateExpense(userId, id, dto.Description, dto.Amount);

        if (expense == null)
        {
            return NotFound(); // 404
        }

        return Ok(ExpenseDto.FromExpense(expense)); // 200
    }

    // DELETE api/users/1/expenses/5
    [HttpDelete("{id}")]
    public IActionResult Delete(int userId, int id)
    {
        bool deleted = _service.DeleteExpense(userId, id);

        if (!deleted)
        {
            return NotFound(); // 404
        }

        return NoContent(); // 204
    }
}