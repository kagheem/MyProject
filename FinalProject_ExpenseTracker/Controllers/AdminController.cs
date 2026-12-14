using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FinalProject_ExpenseTracker.Application;
using FinalProject_ExpenseTracker.Dtos;

namespace FinalProject_ExpenseTracker.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly AdminService _service;

    public AdminController(AdminService service)
    {
        _service = service;
    }

    [HttpGet("users")]
    public ActionResult<List<UserSummaryDto>> GetUsers()
    {
        List<UserSummaryDto> result = _service.GetAllUsers()
            .Select(UserSummaryDto.FromUser)
            .ToList();

        return Ok(result);
    }
}
