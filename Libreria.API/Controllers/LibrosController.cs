using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Libreria.API.Data;
using Libreria.Modelos;

namespace Libreria.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LibrosController : ControllerBase
    {
        private readonly LibreriaAPIContext _context;

        public LibrosController(LibreriaAPIContext context)
        {
            _context = context;
        }

        // GET: api/Libros
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Libro>>> GetLibro()
        {
            // Mantenemos los Include para traer Autor y Biblioteca
            return await _context.Libro
                .Include(l => l.Autor)
                .Include(l => l.Biblioteca)
                .ToListAsync();
        }

        // GET: api/Libros/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Libro>> GetLibro(int id) // CAMBIADO A INT
        {
            var libro = await _context.Libro
                .Include(l => l.Autor)
                .ThenInclude(a=> a.Pais)
                .Include(l => l.Biblioteca)
                .FirstOrDefaultAsync(l => l.Id == id); // BUSCAR POR ID

            if (libro == null)
            {
                return NotFound();
            }

            return libro;
        }

        // PUT: api/Libros/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutLibro(int id, Libro libro) // CAMBIADO A INT
        {
            if (id != libro.Id) // COMPARAR POR ID
            {
                return BadRequest();
            }

            _context.Entry(libro).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!LibroExists(id))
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

        // POST: api/Libros
        [HttpPost]
        public async Task<ActionResult<Libro>> PostLibro(Libro libro)
        {
            _context.Libro.Add(libro);
            await _context.SaveChangesAsync();

            // Ahora el ID se genera automáticamente, así que lo enviamos al CreatedAtAction
            return CreatedAtAction("GetLibro", new { id = libro.Id }, libro);
        }

        // DELETE: api/Libros/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLibro(int id) // CAMBIADO A INT
        {
            var libro = await _context.Libro.FindAsync(id);
            if (libro == null)
            {
                return NotFound();
            }

            _context.Libro.Remove(libro);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool LibroExists(int id) // CAMBIADO A INT
        {
            return _context.Libro.Any(e => e.Id == id);
        }
    }
}
