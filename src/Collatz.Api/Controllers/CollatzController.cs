using Microsoft.AspNetCore.Mvc;
using Collatz.Api.Internal;
using Collatz.Api.Public;

namespace Collatz.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class CollatzController(ICollatzService service) : ControllerBase
{
    /// <summary>
    /// Returns the Collatz sequence for the supplied positive integer value.
    /// </summary>
    /// <param name="value">Positive integer (arbitrary length) passed as route or query.</param>
    [HttpGet("{value}")]
    public ActionResult<CollatzResponse<IReadOnlyList<string>>> Get(string value)
    {
        try
        {
            var sequence = service.Generate(value);
            return Ok(new CollatzResponse<IReadOnlyList<string>>(sequence));
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return BadRequest(new CollatzResponse<IReadOnlyList<string>>
            {
                IsSuccess = false,
                ErrorMessage = ex.Message,
                ErrorDetails = ex.GetType().Name
            });
        }
    }
}