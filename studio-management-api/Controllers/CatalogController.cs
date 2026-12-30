using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using StudioManagement.Repositories;
using StudioManagement.Services;

namespace StudioManagement.Controllers;

public record CatalogRequest([Required(ErrorMessage = "Ad zorunludur.")] string Name);

[ApiController]
[Route("api/{kind:regex(^(rooms|trainers|lesson-types)$)}")]
public class CatalogController(CatalogService service) : ControllerBase
{
    private static Catalog Parse(string kind) => Enum.Parse<Catalog>(kind.Replace("-", ""), true);

    [HttpPost]
    public IActionResult Create(string kind, CatalogRequest request)
    {
        service.Save(Parse(kind), null, request.Name);
        return NoContent();
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(string kind, int id, CatalogRequest request)
    {
        service.Save(Parse(kind), id, request.Name);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(string kind, int id)
    {
        service.Delete(Parse(kind), id);
        return NoContent();
    }
}
