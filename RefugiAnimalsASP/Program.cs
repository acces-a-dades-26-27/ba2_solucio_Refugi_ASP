using System.Reflection;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Microsoft.EntityFrameworkCore;
using RefugiAnimalsASP.Data;
using RefugiAnimalsASP.Services;

var builder = WebApplication.CreateBuilder(args);

// Serveis: tot es registra ABANS de builder.Build()

// El context: la cadena de connexió és a l'appsettings.json ("Refugi").
// El nom de GetConnectionString ha de ser EXACTAMENT el de l'appsettings: si no, arriba null i peta en arrencar
builder.Services.AddDbContext<RefugiContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("Refugi")).UseLazyLoadingProxies());

builder.Services.AddControllers().AddJsonOptions(o =>
{
    var j = o.JsonSerializerOptions;
    j.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    j.Converters.Add(new JsonStringEnumConverter());    // l'espècie surt com a "GOS", no com a 0
    j.PropertyNamingPolicy = null;                      // els noms dels camps, com a la classe (AnimalID, no animalID)
    j.NumberHandling = JsonNumberHandling.Strict;       // els int són integer, no "integer | string"
    // Amb lazy loading, l'objecte és un PROXY (una classe filla que fa EF) i el [JsonIgnore] de la classe
    // no sempre es respecta. Això treu del JSON tota propietat que tingui [JsonIgnore], també als proxies
    j.TypeInfoResolver = new DefaultJsonTypeInfoResolver
    {
        Modifiers =
        {
            t =>
            {
                foreach (var p in t.Properties.ToList())
                {
                    if (p.AttributeProvider is MemberInfo m &&
                        Attribute.IsDefined(m, typeof(JsonIgnoreAttribute), true))
                        t.Properties.Remove(p);
                }
            }
        }
    };
});

// El document OpenAPI es genera amb aquestes opcions: sense Strict, Swagger UI no deixa enviar els int
builder.Services.ConfigureHttpJsonOptions(o =>
    o.SerializerOptions.NumberHandling = JsonNumberHandling.Strict);

// Un per servei que facin servir els controllers
builder.Services.AddScoped<AnimalService>();
builder.Services.AddScoped<AdoptantService>();

builder.Services.AddOpenApi();

var app = builder.Build();

// No fem EnsureCreated perquè volem aprofitar la BD que ja tenim: RefugiAnimals.db, a l'arrel del projecte.
// Si fèssim seed, sí que l'hauríem de fer abans d'inserir (com als apunts de l'Institut).
// Compte: si no troba la BD, EnsureCreated en crearia una de buida i GET /api/animals tornaria [] sense cap error.
// Sense EnsureCreated, peta amb "no such table: Animal" i es veu de seguida que la BD no és on toca

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();                       // genera /openapi/v1.json
    app.UseSwaggerUI(o =>                   // pàgina /swagger que llegeix aquest JSON
        o.SwaggerEndpoint("/openapi/v1.json", "RefugiAnimalsASP v1"));
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
