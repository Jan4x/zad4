using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using zadanie4.Data;
using zadanie4.Models;    
using zadanie4.ViewModels;

namespace zadanie4.Controllers
{
    public class QuizController : Controller
    {
        private readonly AppDbContext _context;

        public QuizController(AppDbContext context)
        {
            _context = context;
        }

       
        public IActionResult Index()
        {
            var pytania = _context.Pytania
                .Include(p => p.Odpowiedzi)
                .OrderBy(p => p.Id)
                .ToList();

            var vm = new QuizViewModel { Pytania = pytania };
            return View(vm);
        }

        [HttpPost]
        public IActionResult Submit(QuizViewModel model)
        {
            if (model.WybraneOdpowiedzi == null || !model.WybraneOdpowiedzi.Any())
                return RedirectToAction("Index");

            var profil = new ProfilUzytkownika
            {
                Imie = model.Imie ?? "Anonim"
            };


          
            var ids = model.WybraneOdpowiedzi.Values.ToList();
            var odpowiedzi = _context.Odpowiedzi
                .Where(o => ids.Contains(o.Id))
                .ToList();

            foreach (var odp in odpowiedzi)
            {
                profil.Cialo += odp.PunktyCialo;
                profil.Umysl += odp.PunktyUmysl;
                profil.Relacje += odp.PunktyRelacje;
                profil.Praca += odp.PunktyPraca;
                profil.Duchowosc += odp.PunktyDuchowosc;
            }

            _context.Profile.Add(profil);
            _context.SaveChanges();

            return RedirectToAction("Result", new { id = profil.Id });
        }

       
        public IActionResult Result(int id)
        {
            var profil = _context.Profile.FirstOrDefault(p => p.Id == id);

            if (profil == null)
                return NotFound();

            return View(profil);
        }
    }
}