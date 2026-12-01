using Microsoft.AspNetCore.Mvc;
using RefugiAnimalsASP.Services;

namespace RefugiAnimalsASP.Controllers;

[ApiController]
[Route("api/adoptants")]
public class AdoptantsController : ControllerBase
{
    private readonly AdoptantService _adoptantService;

    public AdoptantsController(AdoptantService adoptantService)
    {
        _adoptantService = adoptantService;
    }

    // e · GET /api/adoptants/12345678Z/animals
    [HttpGet("{dni}/animals")]
    public async Task<IActionResult> GetAnimals(string dni)
    {
        return await _adoptantService.GetAnimals(dni);
    }
}
