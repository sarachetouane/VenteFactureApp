using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using gestionVenteFact.Data;
using gestionVenteFact.Models;

namespace gestionVenteFact.Controllers
{
    public class BonCommandesController : Controller
    {
        private readonly AppDbContext _context;

        public BonCommandesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: BonCommandes
        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.BonCommandes.Include(b => b.Commande);
            return View(await appDbContext.ToListAsync());
        }

        // GET: BonCommandes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bonCommande = await _context.BonCommandes
                .Include(b => b.Commande)
                .FirstOrDefaultAsync(m => m.IdBon == id);
            if (bonCommande == null)
            {
                return NotFound();
            }

            return View(bonCommande);
        }

        // GET: BonCommandes/Create
        public IActionResult Create()
        {
            ViewData["IdCMD"] = new SelectList(_context.Commandes, "IdCMD", "IdCMD");
            return View();
        }

        // POST: BonCommandes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdBon,NumBC,Date,IdCMD")] BonCommande bonCommande)
        {
            if (ModelState.IsValid)
            {
                _context.Add(bonCommande);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdCMD"] = new SelectList(_context.Commandes, "IdCMD", "IdCMD", bonCommande.IdCMD);
            return View(bonCommande);
        }

        // GET: BonCommandes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bonCommande = await _context.BonCommandes.FindAsync(id);
            if (bonCommande == null)
            {
                return NotFound();
            }
            ViewData["IdCMD"] = new SelectList(_context.Commandes, "IdCMD", "IdCMD", bonCommande.IdCMD);
            return View(bonCommande);
        }

        // POST: BonCommandes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdBon,NumBC,Date,IdCMD")] BonCommande bonCommande)
        {
            if (id != bonCommande.IdBon)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(bonCommande);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BonCommandeExists(bonCommande.IdBon))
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
            ViewData["IdCMD"] = new SelectList(_context.Commandes, "IdCMD", "IdCMD", bonCommande.IdCMD);
            return View(bonCommande);
        }

        // GET: BonCommandes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bonCommande = await _context.BonCommandes
                .Include(b => b.Commande)
                .FirstOrDefaultAsync(m => m.IdBon == id);
            if (bonCommande == null)
            {
                return NotFound();
            }

            return View(bonCommande);
        }

        // POST: BonCommandes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var bonCommande = await _context.BonCommandes.FindAsync(id);
            if (bonCommande != null)
            {
                _context.BonCommandes.Remove(bonCommande);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BonCommandeExists(int id)
        {
            return _context.BonCommandes.Any(e => e.IdBon == id);
        }
    }
}
