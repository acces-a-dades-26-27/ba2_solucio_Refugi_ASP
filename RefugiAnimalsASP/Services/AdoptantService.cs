using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RefugiAnimalsASP.Data;
using RefugiAnimalsASP.Models;

namespace RefugiAnimalsASP.Services;

public class AdoptantService
{
    private const int MAX_ANIMALS = 3;
    private RefugiContext _context;

    // El context arriba pel constructor: si no s'inicialitza, _context és null i peta (NullReferenceException)
    public AdoptantService(RefugiContext context)
    {
        _context = context;
    }

    // ---- No cal per a aquesta entrega (ASP S2). Es descomenta a les sessions que ho facin servir ----
//     // Nivell 1: per mostrar els adoptants, el Program ho demana al servei (com GetTots d'animals)
//     public List<Adoptant> GetTots()
//     {
//         List<Adoptant> llista = _context.Adoptant
//             .OrderBy(a => a.AdoptantID)
//             .ToList();
//         return llista;
//     }

    // ASP · S1 · e · GET /api/adoptants/{dni}/animals
    public async Task<IActionResult> GetAnimals(string dni)
    {
        Adoptant? adoptant = await _context.Adoptant.FirstOrDefaultAsync(a => a.DNI == dni);
        if (adoptant == null)
        {
            return new NotFoundObjectResult($"No hi ha cap adoptant amb el DNI {dni}");    // 404
        }
        // adoptant.Animals el carrega el lazy loading. Un adoptant sense animals: 200 amb [], no 404
        return new OkObjectResult(adoptant.Animals);    // 200
    }

    // ASP · S2 · Nivell 2 · i · PUT /api/adoptants/{dni}/adopta/{codiXip}
    // L'Adoptar del Refugi, descomentat i passat a API. Els canvis respecte de la versió de consola:
    //   bool → async Task<IActionResult>, FirstOrDefault → await FirstOrDefaultAsync,
    //   cada "Console.WriteLine + return false" → return amb el codi d'estat, SaveChanges → await SaveChangesAsync.
    // Les comprovacions, en l'ordre de l'enunciat: un animal adoptat d'un gos sense jardí ha de donar 409, no 400
    public async Task<IActionResult> Adoptar(string dni, string codiXip)
    {
        // Busquem per un camp que no és la clau: FindAsync només val per a l'AdoptantID
        Adoptant? adoptant = await _context.Adoptant.FirstOrDefaultAsync(a => a.DNI == dni);
        if (adoptant == null)
        {
            return new NotFoundObjectResult($"No hi ha cap adoptant amb el DNI {dni}");    // 404
        }

        Animal? animal = await _context.Animal.FirstOrDefaultAsync(a => a.Xip.Codi == codiXip);
        if (animal == null)
        {
            return new NotFoundObjectResult($"No hi ha cap animal amb el xip {codiXip}");    // 404
        }

        // N'hi ha prou amb EstaAdoptat. Res de animal.Adoptant.Animals.Contains(animal):
        // si l'animal no està adoptat, animal.Adoptant és null i peta (NullReferenceException) → 500
        if (animal.EstaAdoptat)
        {
            return new ConflictObjectResult($"{animal.Nom} ja està adoptat");    // 409
        }

        // Especie és un enum: es compara amb Especie.GOS.
        // animal.Especie.Equals("GOS") compara un enum amb un string i sempre dona false: el gos passa.
        // 400 i no 409: és la petició la que no té sentit (aquest adoptant no pot tenir gossos)
        if (animal.Especie == Especie.GOS && !adoptant.TeJardi)
        {
            return new BadRequestObjectResult($"{animal.Nom} és un gos i {adoptant.Nom} no té jardí");    // 400
        }

        // adoptant.Animals el carrega el lazy loading.
        // >= i no >: amb > n'hi caben 4. També val: await _context.Animal.CountAsync(a => a.Adoptant == adoptant)
        if (adoptant.Animals.Count >= MAX_ANIMALS)
        {
            return new ConflictObjectResult($"{adoptant.Nom} ja té {MAX_ANIMALS} animals adoptats");    // 409
        }

        animal.Adoptant = adoptant;             // relacionar: EF omple la columna AdoptantID
        animal.EstaAdoptat = true;
        animal.DataAdopcio = DateTime.Today;

        // Un animal adoptat deixa de tenir voluntaris: Clear() esborra totes les seves files de Cura.
        // Els voluntaris no s'esborren, només la relació.
        // Així NO: foreach (Voluntari v in animal.Voluntaris) { animal.Voluntaris.Remove(v); }
        // treure elements de la llista que estàs recorrent peta (InvalidOperationException)
        animal.Voluntaris.Clear();

        // Error típic: comprovar-ho tot, retornar el 200 i oblidar-se de desar. Es veu amb el GET de S1 (e)
        await _context.SaveChangesAsync();
        return new OkObjectResult($"{adoptant.Nom} {adoptant.Cognoms} ha adoptat {animal.Nom}");    // 200
    }

    // ---- No cal per a aquesta entrega (ASP S2). Es descomenta a les sessions que ho facin servir ----
//     // Nivell 2 · d
//     public bool Retornar(string codiXip)
//     {
//         Animal? animal = _context.Animal.FirstOrDefault(a => a.Xip.Codi == codiXip);
//         if (animal == null)
//         {
//             Console.WriteLine($"No es pot retornar: no hi ha cap animal amb el xip {codiXip}");
//             return false;
//         }
//
//         // Compte amb la condició: el que NO es pot retornar és un animal que NO està adoptat
//         if (!animal.EstaAdoptat)
//         {
//             Console.WriteLine($"No es pot retornar: {animal.Nom} no està adoptat");
//             return false;
//         }
//
//         // Llegim l'adoptant (el lazy loading el carrega) abans de treure'l: el fem servir al missatge
//         // i així EF té carregada la relació que canviem
//         string adoptant;
//         if (animal.Adoptant != null)
//         {
//             adoptant = $"{animal.Adoptant.Nom} {animal.Adoptant.Cognoms}";
//         }
//         else
//         {
//             adoptant = "(sense adoptant)";
//         }
//        
//
//         animal.Adoptant = null;                 // treure la relació: AdoptantID = NULL. No s'esborra res
//         animal.EstaAdoptat = false;
//         animal.DataAdopcio = null;
//         animal.DataEntrada = DateTime.Today;    // torna a entrar al refugi avui
//         _context.SaveChanges();
//         Console.WriteLine($"{animal.Nom} torna al refugi (l'havia adoptat {adoptant})");
//         return true;
//     }
//
//     // Nivell 3
//     public void LlistatAdoptants(int minAnimals)
//     {
//         // UNA sola consulta: el filtre i l'ordre els fa la BD amb el recompte de la col·lecció
//         // (EF ho tradueix a un SELECT COUNT(*) FROM Animal WHERE AdoptantID = ...).
//         // De MÉS a menys: OrderByDescending. I no .ToList() abans del Where: això portaria tots els adoptants a memòria
//         List<Adoptant> llista = _context.Adoptant
//             .Where(a => a.Animals.Count >= minAnimals)
//             .OrderByDescending(a => a.Animals.Count)
//             .ToList();
//
//         // Si vols que el recompte també surti de la mateixa consulta (sense lazy loading en el foreach):
//         //   .Select(a => new { NomComplet = a.Nom + " " + a.Cognoms, NumAnimals = a.Animals.Count })
//
//         if (llista.Count == 0)
//         {
//             Console.WriteLine($"Cap adoptant té {minAnimals} animals o més");
//             return;
//         }
//         // La funció és void: ha d'escriure ella per consola (Console, no Debug.WriteLine, que no surt a la consola)
//         foreach (Adoptant a in llista)
//         {
//             Console.WriteLine($"{a.Nom} {a.Cognoms}: {a.Animals.Count} animals");
//         }
//     }
}
