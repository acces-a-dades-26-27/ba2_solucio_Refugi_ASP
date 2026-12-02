using Microsoft.AspNetCore.Mvc;
using RefugiAnimalsASP.DTOs;    // S2 · el DTO del POST
using RefugiAnimalsASP.Services;

namespace RefugiAnimalsASP.Controllers;

// El controller només rep la petició i delega: cap consulta ni cap if aquí
[ApiController]
[Route("api/animals")]
public class AnimalsController : ControllerBase
{
    private readonly AnimalService _animalService;

    // El servei arriba pel constructor perquè està registrat al Program amb AddScoped.
    // Si no està registrat: "Unable to resolve service for type 'AnimalService'"
    public AnimalsController(AnimalService animalService)
    {
        _animalService = animalService;
    }

    // a · GET /api/animals
    [HttpGet]
    public async Task<IActionResult> GetTots()
    {
        return await _animalService.GetTots();
    }

    // b · GET /api/animals/3
    // {id:int}: només encaixa si és un número. Així /api/animals/cerca no es confon amb un id
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetAnimal(int id)
    {
        return await _animalService.GetAnimal(id);
    }

    // c · GET /api/animals/disponibles/gos
    // Arriba com a string: si el paràmetre fos Especie, amb "drac" ASP.NET retornaria ell un 400
    // abans d'entrar al servei, i no és el servei qui decideix
    [HttpGet("disponibles/{especie}")]
    public async Task<IActionResult> GetDisponibles(string especie)
    {
        return await _animalService.GetDisponibles(especie);
    }

    // d · GET /api/animals/xip/724098100000001
    [HttpGet("xip/{codi}")]
    public async Task<IActionResult> CercaPerXip(string codi)
    {
        return await _animalService.CercaPerXip(codi);
    }

    // f · GET /api/animals/cerca?text=lu
    // [FromQuery]: el valor ve de després del ?, no de la ruta.
    // string? : sense el ?, si no s'envia text, [ApiController] retorna ell un 400 automàtic
    [HttpGet("cerca")]
    public async Task<IActionResult> CercaPerNom([FromQuery] string? text)
    {
        return await _animalService.CercaPerNom(text);
    }

    // ================================================================
    // ASP · S2
    // ================================================================

    // g · POST /api/animals
    // El DTO arriba del body sense posar [FromBody]: amb [ApiController], un objecte es llegeix del body.
    // [ApiController] també valida les anotacions del DTO: si alguna falla, 400 i aquí ni s'entra.
    // Error típic: rebre un Animal en lloc d'un AnimalDTO. Swagger demana l'AnimalID, la QuotaAdopcio...
    // i no hi ha xip on posar el codi (és [JsonIgnore])
    [HttpPost]
    public async Task<IActionResult> CrearAnimal(AnimalDTO dto)
    {
        return await _animalService.CrearAnimal(dto);
    }

    // h · DELETE /api/animals/3
    // Mateixa ruta que el GET b, però amb un altre verb: no es trepitgen
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> EsborrarAnimal(int id)
    {
        return await _animalService.EsborrarAnimal(id);
    }

    // j · PUT /api/animals/1?nom=Lunita&pes=23.5
    // L'id ve de la ruta i el nom i el pes de després del ?: [FromQuery].
    // Tots dos amb ?: si no, el que no s'envia o dona un 400 automàtic (string) o arriba com a 0 (double)
    [HttpPut("{id:int}")]
    public async Task<IActionResult> ModificarAnimal(int id, [FromQuery] string? nom, [FromQuery] double? pes)
    {
        return await _animalService.ModificarAnimal(id, nom, pes);
    }
}
