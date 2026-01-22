using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using APIEmpleados.Data;
using APIEmpleados.Models;

namespace APIEmpleados.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmpleadosController : ControllerBase
{
    private readonly EmpleadosContext _context;

    public EmpleadosController(EmpleadosContext context)
    {
        _context = context;
    }

    // GET: api/empleados
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Empleado>>> GetEmpleados()
    {
        return await _context.Empleados.ToListAsync();
    }

    // GET: api/empleados/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Empleado>> GetEmpleado(int id)
    {
        var empleado = await _context.Empleados.FindAsync(id);

        if (empleado == null)
        {
            return NotFound();
        }

        return empleado;
    }

    // POST: api/empleados
    [HttpPost]
    public async Task<ActionResult<Empleado>> PostEmpleado(Empleado empleado)
    {
        // Convertir DateTime a UTC si no lo está
        if (empleado.FechaContratacion.Kind == DateTimeKind.Unspecified)
        {
            empleado.FechaContratacion = DateTime.SpecifyKind(empleado.FechaContratacion, DateTimeKind.Utc);
        }
        else if (empleado.FechaContratacion.Kind == DateTimeKind.Local)
        {
            empleado.FechaContratacion = empleado.FechaContratacion.ToUniversalTime();
        }

        _context.Empleados.Add(empleado);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetEmpleado), new { id = empleado.Id }, empleado);
    }

    // PUT: api/empleados/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutEmpleado(int id, Empleado empleado)
    {
        if (id != empleado.Id)
        {
            return BadRequest();
        }

        // Convertir DateTime a UTC si no lo está
        if (empleado.FechaContratacion.Kind == DateTimeKind.Unspecified)
        {
            empleado.FechaContratacion = DateTime.SpecifyKind(empleado.FechaContratacion, DateTimeKind.Utc);
        }
        else if (empleado.FechaContratacion.Kind == DateTimeKind.Local)
        {
            empleado.FechaContratacion = empleado.FechaContratacion.ToUniversalTime();
        }

        _context.Entry(empleado).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!EmpleadoExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // DELETE: api/empleados/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEmpleado(int id)
    {
        var empleado = await _context.Empleados.FindAsync(id);
        if (empleado == null)
        {
            return NotFound();
        }

        _context.Empleados.Remove(empleado);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool EmpleadoExists(int id)
    {
        return _context.Empleados.Any(e => e.Id == id);
    }
}
