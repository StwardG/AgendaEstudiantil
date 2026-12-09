using AgendaApi.Data;
using AgendaApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgendaApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MateriasController(AgendaContext db) : ControllerBase
{
    // GET api/materias -> materias ordenadas por nombre
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Materia>>> Get()
    {
        return await db.Materias.OrderBy(m => m.Nombre).ToListAsync();
    }
}
