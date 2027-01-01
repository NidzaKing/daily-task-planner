using System.Security.Claims;
using DailyTaskPlanner.Common.Enums;
using Microsoft.AspNetCore.Mvc;

namespace DailyTaskPlanner.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public abstract class ApiControllerBase : ControllerBase
{
    /// <summary>ID prijavljenog korisnika, pročitan iz JWT tokena.</summary>
    protected int CurrentUserId
    {
        get
        {
            string? value = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(value, out int id)
                ? id
                : throw new InvalidOperationException("The access token does not contain a valid user id.");
        }
    }

    protected static bool Succeeded(ResultStatus status) => (int)status is >= 200 and < 300;

    /// <summary>Greška u standardnom ProblemDetails formatu; HTTP kod = vrednost enuma.</summary>
    protected ObjectResult Fail(ResultStatus status, string message) =>
        Problem(detail: message, statusCode: (int)status);
}