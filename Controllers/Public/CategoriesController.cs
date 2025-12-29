using Far7tnaBackend.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Far7tnaBackend.Api.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _service;

    public CategoriesController(ICategoryService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] string? search = null)
        => Ok(await _service.GetActiveForPublicAsync(search));
}
