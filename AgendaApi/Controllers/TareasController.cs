using AgendaApi.Data;
using AgendaApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgendaApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TareasController(AgendaContext db) : ControllerBase
{
    // GET api/tareas            -> todas las tareas
    // GET api/tareas?completada=true -> solo las completadas
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Tarea>>> Get(bool? completada)
    {
        var consulta = db.Tareas.AsQueryable();
        if (completada.HasValue)
            consulta = consulta.Where(t => t.Completada == completada.Value);

        return await consulta
            .OrderBy(t => t.Completada)
            .ThenBy(t => t.FechaEntrega)
            .ToListAsync();
    }

    // GET api/tareas/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Tarea>> GetPorId(int id)
    {
        var tarea = await db.Tareas.FindAsync(id);
        return tarea is null ? NotFound() : tarea;
    }

    // POST api/tareas  -> crea una tarea y responde 201 con la tarea creada
    [HttpPost]
    public async Task<ActionResult<Tarea>> Post(Tarea tarea)
    {
        tarea.Id = 0;
        db.Tareas.Add(tarea);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetPorId), new { id = tarea.Id }, tarea);
    }

    // PUT api/tareas/5  -> reemplaza la tarea; responde 204 sin contenido
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, Tarea tarea)
    {
        if (id != tarea.Id)
            return BadRequest("El Id de la URL no coincide con el de la tarea.");
        if (!await db.Tareas.AnyAsync(t => t.Id == id))
            return NotFound();

        db.Entry(tarea).State = EntityState.Modified;
        await db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE api/tareas/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var tarea = await db.Tareas.FindAsync(id);
        if (tarea is null)
            return NotFound();

        db.Tareas.Remove(tarea);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
