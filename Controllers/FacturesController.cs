using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using gestionVenteFact.Data;
using gestionVenteFact.Models;
using Microsoft.Extensions.Logging;

namespace gestionVenteFact.Controllers
{
    public class FacturesController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<FacturesController> _logger;

        public FacturesController(AppDbContext context, ILogger<FacturesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: Factures
        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.Factures.Include(f => f.Commande);
            return View(await appDbContext.ToListAsync());
        }

        // GET: Factures/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var facture = await _context.Factures
                .Include(f => f.Commande)
                .FirstOrDefaultAsync(m => m.IdF == id);
            if (facture == null)
            {
                return NotFound();
            }

            return View(facture);
        }

        // GET: Factures/Create
        public IActionResult Create()
        {
            ViewData["IdCMD"] = new SelectList(_context.Commandes, "IdCMD", "IdCMD");
            return View();
        }

        // GET: Factures/CreatePost
        public IActionResult CreatePost()
        {
            ViewData["IdCMD"] = new SelectList(_context.Commandes, "IdCMD", "IdCMD");
            return View();
        }

        // POST: Factures/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdF,DateFacture,MontantTotal,IdCMD")] Facture facture)
        {
            _logger.LogInformation("DEBUG: Méthode Create Facture appelée");
            _logger.LogInformation("DEBUG: Facture reçue: DateFacture={DateFacture}, MontantTotal={MontantTotal}, IdCMD={IdCMD}", 
                facture.DateFacture, facture.MontantTotal, facture.IdCMD);
            
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(facture);
                    _logger.LogInformation("DEBUG: Facture ajoutée au contexte");
                    
                    await _context.SaveChangesAsync();
                    _logger.LogInformation("DEBUG: SaveChangesAsync réussi");
                    
                    _logger.LogInformation("Facture créée id={Id}", facture.IdF);
                    TempData["Success"] = "Facture créée avec succès.";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "DEBUG: Erreur lors de la sauvegarde de la facture");
                    ModelState.AddModelError("", "Erreur lors de la sauvegarde: " + ex.Message);
                }
            }
            else
            {
                _logger.LogWarning("DEBUG: ModelState invalide pour la facture");
                foreach (var state in ModelState)
                {
                    foreach (var error in state.Value.Errors)
                    {
                        _logger.LogWarning("DEBUG: Erreur {Key}: {Error}", state.Key, error.ErrorMessage);
                    }
                }
            }

            ViewData["IdCMD"] = new SelectList(_context.Commandes, "IdCMD", "IdCMD", facture.IdCMD);
            return View(facture);
        }

        // GET: Factures/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var facture = await _context.Factures.FindAsync(id);
            if (facture == null)
            {
                return NotFound();
            }
            ViewData["IdCMD"] = new SelectList(_context.Commandes, "IdCMD", "IdCMD", facture.IdCMD);
            return View(facture);
        }

        // POST: Factures/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdF,DateFacture,MontantTotal,IdCMD")] Facture facture)
        {
            if (id != facture.IdF)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(facture);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FactureExists(facture.IdF))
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
            ViewData["IdCMD"] = new SelectList(_context.Commandes, "IdCMD", "IdCMD", facture.IdCMD);
            return View(facture);
        }

        // GET: Factures/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var facture = await _context.Factures
                .Include(f => f.Commande)
                .FirstOrDefaultAsync(m => m.IdF == id);
            if (facture == null)
            {
                return NotFound();
            }

            return View(facture);
        }

        // POST: Factures/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var facture = await _context.Factures.FindAsync(id);
            if (facture != null)
            {
                _context.Factures.Remove(facture);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool FactureExists(int id)
        {
            return _context.Factures.Any(e => e.IdF == id);
        }
    }
}
