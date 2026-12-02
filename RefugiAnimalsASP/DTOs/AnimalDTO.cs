using System.ComponentModel.DataAnnotations;

namespace RefugiAnimalsASP.DTOs;

// ASP · S2 · El JSON que arriba al body del POST /api/animals.
// No és una entitat: no té AnimalID, ni DbSet, ni navegacions. Només el que envia el client.
// Les anotacions les comprova [ApiController] ABANS d'entrar al controller:
// si alguna falla, retorna ell un 400 i el servei ni s'executa. Cap if per a això.
public class AnimalDTO
{
    // = "": sense valor inicial, Rider avisa que un string no nullable pot quedar null.
    // [Required] també rebutja el text buit "", o sigui que el valor inicial no es cola
    [Required]
    [MaxLength(50)]
    public string Nom { get; set; } = "";

    // string, NO Especie: el servei el passa a enum i decideix el 400.
    // Si fos Especie, amb "drac" el 400 el donaria ASP.NET en llegir el JSON, abans d'arribar al servei
    [Required]
    public string Especie { get; set; } = "";

    // bool i DateTime no porten [Required]: si no arriben, valen false i 01/01/0001, no null
    public bool EsFemella { get; set; }

    public DateTime DataNaixement { get; set; }

    // 200 → 400 automàtic. Error típic: posar el [Range] només al model Animal.
    // Al model EF no el comprova, i a la nostra BD el CHECK faria petar el SaveChanges (500)
    [Range(0.1, 100)]
    public double Pes { get; set; }

    // Exactament 15: StringLength amb MinimumLength. [MaxLength(15)] sol deixa passar un codi de 10
    [Required]
    [StringLength(15, MinimumLength = 15)]
    // Ampliació opcional: a la nostra BD hi ha un CHECK que només deixa dígits. Així els randoms de swagger surten alineats.
    // Sense aquesta anotació, 15 lletres passen la validació i el SaveChanges peta (500)
    [RegularExpression("^[0-9]{15}$")]
    public string CodiXip { get; set; } = "";
}
