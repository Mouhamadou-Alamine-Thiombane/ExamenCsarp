using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WebApplication1.Controllers
{
    public class InscriptionController : Controller
    {
        private readonly ApplicationDbContext _context;

        public InscriptionController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Create()
        {
            return View();
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Inscription inscription)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    inscription.Date = DateTime.Now;
                    _context.Inscriptions.Add(inscription);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Erreur lors de la création: {ex.Message}");
                }
            }
            return View(inscription);
        }

        public async Task<IActionResult> ParClasse(string classeCode)
        {
            if (string.IsNullOrEmpty(classeCode))
            {
                return View(new List<Inscription>());
            }

            var inscriptions = await _context.Inscriptions
                .Where(i => i.ClasseCode == classeCode)
                .OrderByDescending(i => i.Date)
                .ToListAsync();
                
            ViewBag.ClasseCode = classeCode;
            return View(inscriptions);
        }

        public async Task<IActionResult> Index()
        {
    
    var totalInscriptions = await _context.Inscriptions.CountAsync();
    var totalEtudiants = await _context.Etudiants.CountAsync();
    var totalClasses = await _context.Classes.CountAsync();
    var totalAnnees = await _context.AnneesScolaires.CountAsync();
    
    ViewBag.TotalInscriptions = totalInscriptions;
    ViewBag.TotalEtudiants = totalEtudiants;
    ViewBag.TotalClasses = totalClasses;
    ViewBag.TotalAnnees = totalAnnees;
    
    return View();
}
    }
}