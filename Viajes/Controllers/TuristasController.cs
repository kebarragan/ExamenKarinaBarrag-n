using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Viajes.Data;
using Viajes.Models;

namespace Viajes.Controllers
{
    public class TuristasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TuristasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Turistas
        public async Task<IActionResult> Index()
        {
            return View(await _context.Turistas.ToListAsync());
        }

        // GET: Turistas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var turistas = await _context.Turistas
                .FirstOrDefaultAsync(m => m.Id == id);
            if (turistas == null)
            {
                return NotFound();
            }

            return View(turistas);
        }

        // GET: Turistas/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Turistas/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nombre,Apellido,Email,Telefono")] Turistas turistas)
        {
            if (ModelState.IsValid)
            {
                _context.Add(turistas);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(turistas);
        }

        // GET: Turistas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var turistas = await _context.Turistas.FindAsync(id);
            if (turistas == null)
            {
                return NotFound();
            }
            return View(turistas);
        }

        // POST: Turistas/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Apellido,Email,Telefono")] Turistas turistas)
        {
            if (id != turistas.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(turistas);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TuristasExists(turistas.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(turistas);
        }

        // GET: Turistas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var turistas = await _context.Turistas
                .FirstOrDefaultAsync(m => m.Id == id);
            if (turistas == null)
            {
                return NotFound();
            }

            return View(turistas);
        }

        // POST: Turistas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var turistas = await _context.Turistas.FindAsync(id);
            if (turistas != null)
            {
                _context.Turistas.Remove(turistas);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TuristasExists(int id)
        {
            return _context.Turistas.Any(e => e.Id == id);
        }
    }
}
