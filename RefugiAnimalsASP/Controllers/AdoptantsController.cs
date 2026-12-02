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

    // ASP · S2 · i · PUT /api/adoptants/12345678Z/adopta/724098100000001
    // PUT i no POST: no es crea res, es canvia l'animal (té adoptant). Amb POST, -10%.
    // Els noms entre {} han de ser els dels paràmetres: amb {DNI} a la ruta i dni al mètode també lliga
    // (no distingeix majúscules). Amb {id} a la ruta i dni al mètode, ASP.NET busca dni després del ?,
    // no el troba i retorna ell un 400 sense entrar al servei
    [HttpPut("{dni}/adopta/{codiXip}")]
    public async Task<IActionResult> Adoptar(string dni, string codiXip)
    {
        return await _adoptantService.Adoptar(dni, codiXip);
    }
}
