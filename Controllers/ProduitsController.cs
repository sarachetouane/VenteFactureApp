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
    public class ProduitsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<ProduitsController> _logger;

        public ProduitsController(AppDbContext context, ILogger<ProduitsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: Produits
        public async Task<IActionResult> Index()
        {
            return View(await _context.Produits.ToListAsync());
        }

        // GET: Produits/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var produit = await _context.Produits
                .FirstOrDefaultAsync(m => m.IdPR == id);
            if (produit == null)
            {
                return NotFound();
            }

            return View(produit);
        }

        // GET: Produits/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Produits/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdPR,Nom,Description,Prix,QuantiteStock")] Produit produit)
        {
            _logger.LogInformation("DEBUG: Méthode Create Produit appelée");
            _logger.LogInformation("DEBUG: Produit reçu: Nom={Nom}, Prix={Prix}, QuantiteStock={QuantiteStock}", 
                produit.Nom, produit.Prix, produit.QuantiteStock);
            
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(produit);
                    _logger.LogInformation("DEBUG: Produit ajouté au contexte");
                    
                    await _context.SaveChangesAsync();
                    _logger.LogInformation("DEBUG: SaveChangesAsync réussi");
                    
                    _logger.LogInformation("Produit créé id={Id}", produit.IdPR);
                    TempData["Success"] = "Produit créé avec succès.";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "DEBUG: Erreur lors de la sauvegarde du produit");
                    ModelState.AddModelError("", "Erreur lors de la sauvegarde: " + ex.Message);
                }
            }
            else
            {
                _logger.LogWarning("DEBUG: ModelState invalide pour le produit");
                foreach (var state in ModelState)
                {
                    foreach (var error in state.Value.Errors)
                    {
                        _logger.LogWarning("DEBUG: Erreur {Key}: {Error}", state.Key, error.ErrorMessage);
                    }
                }
            }

            return View(produit);
        }

        // GET: Produits/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var produit = await _context.Produits.FindAsync(id);
            if (produit == null)
            {
                return NotFound();
            }
            return View(produit);
        }

        // POST: Produits/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdPR,Nom,Description,Prix,QuantiteStock")] Produit produit)
        {
            if (id != produit.IdPR)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(produit);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProduitExists(produit.IdPR))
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
            return View(produit);
        }

        // GET: Produits/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var produit = await _context.Produits
                .FirstOrDefaultAsync(m => m.IdPR == id);
            if (produit == null)
            {
                return NotFound();
            }

            return View(produit);
        }

        // POST: Produits/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var produit = await _context.Produits.FindAsync(id);
            if (produit != null)
            {
                _context.Produits.Remove(produit);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProduitExists(int id)
        {
            return _context.Produits.Any(e => e.IdPR == id);
        }
    }
}
